using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Commands.SaveDeliveryCustomer;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public sealed record DeliveryCustomerSelection(CustomerDto Customer, int DeliveryZoneId, string Address, bool IsNew, bool WasUpdated);

public partial class PosDeliveryCustomerModal
{
    private CustomerDto? _matchedCustomer;
    private string _phone = string.Empty;
    private string _name = string.Empty;
    private int _zoneId;
    private string _address = string.Empty;
    private bool _showSuggestions;
    private string? _error;
    private bool _saving;
    private bool _wasOpen;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool Open { get; set; }
    [Parameter, EditorRequired] public IReadOnlyList<CustomerDto> Customers { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<DeliveryZoneDto> Zones { get; set; } = [];
    [Parameter] public int CurrentCustomerId { get; set; }
    [Parameter] public int CurrentZoneId { get; set; }
    [Parameter] public string? CurrentAddress { get; set; }
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
    [Parameter] public EventCallback<DeliveryCustomerSelection> OnConfirm { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    protected override void OnParametersSet()
    {
        if (Open && !_wasOpen)
        {
            _error = null;
            _showSuggestions = false;
            var existing = CurrentCustomerId > 0 ? Customers.FirstOrDefault(c => c.Id == CurrentCustomerId) : null;
            if (existing is not null)
            {
                PickCustomer(existing);
                if (CurrentZoneId > 0) _zoneId = CurrentZoneId;
                if (!string.IsNullOrWhiteSpace(CurrentAddress)) _address = CurrentAddress;
            }
            else
            {
                _matchedCustomer = null;
                _phone = string.Empty;
                _name = string.Empty;
                _zoneId = CurrentZoneId;
                _address = CurrentAddress ?? string.Empty;
            }
        }

        _wasOpen = Open;
    }

    private IReadOnlyList<CustomerDto> Suggestions
    {
        get
        {
            var q = _phone.Trim();
            if (q.Length < 2) return [];
            return Customers
                .Where(c => !string.IsNullOrWhiteSpace(c.Phone) && c.Phone.Contains(q, StringComparison.OrdinalIgnoreCase))
                .Take(6)
                .ToList();
        }
    }

    private void OnPhoneInput(ChangeEventArgs e)
    {
        _phone = e.Value?.ToString() ?? string.Empty;
        _error = null;
        var q = _phone.Trim();

        if (q.Length >= 7)
        {
            var exact = Customers.FirstOrDefault(c =>
                !string.IsNullOrWhiteSpace(c.Phone)
                && c.Phone.Trim().Equals(q, StringComparison.OrdinalIgnoreCase));
            if (exact is not null)
            {
                PickCustomer(exact);
                return;
            }
        }

        _matchedCustomer = null;
        _showSuggestions = q.Length >= 2;
    }

    private void PickCustomer(CustomerDto customer)
    {
        _matchedCustomer = customer;
        _phone = customer.Phone ?? string.Empty;
        _name = customer.Name;
        _zoneId = customer.DeliveryZoneId ?? 0;
        _address = customer.Address ?? string.Empty;
        _showSuggestions = false;
        _error = null;
    }

    private void ClearMatched()
    {
        _matchedCustomer = null;
        _name = string.Empty;
        _zoneId = 0;
        _address = string.Empty;
        _showSuggestions = false;
    }

    private async Task ConfirmAsync()
    {
        _error = null;
        var phone = _phone.Trim();
        var name = _name.Trim();
        var address = _address.Trim();

        if (string.IsNullOrWhiteSpace(phone))
        {
            _error = L["Customers.Field.Phone"];
            return;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            _error = L["Customers.Field.Name"];
            return;
        }

        if (_zoneId <= 0 && Zones.Count > 0)
        {
            _error = L["Delivery.Zone"];
            return;
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            _error = L["Delivery.Address"];
            return;
        }

        _saving = true;
        try
        {
            var isNew = _matchedCustomer is null;
            var changed = isNew
                || !string.Equals(_matchedCustomer!.Name, name, StringComparison.Ordinal)
                || !string.Equals(_matchedCustomer.Phone, phone, StringComparison.Ordinal)
                || !string.Equals(_matchedCustomer.Address, address, StringComparison.Ordinal)
                || _matchedCustomer.DeliveryZoneId != (_zoneId > 0 ? _zoneId : null);

            CustomerDto finalCustomer;
            if (changed)
            {
                var result = await Sender.Send(new SaveDeliveryCustomerCommand(
                    _matchedCustomer?.Id,
                    name,
                    phone,
                    address,
                    _zoneId > 0 ? _zoneId : null));

                if (!result.IsSuccess || result.Value is null)
                {
                    _error = string.Join(" ", result.Errors.Select(err => L[err].Value));
                    return;
                }

                finalCustomer = result.Value;
            }
            else
            {
                finalCustomer = _matchedCustomer!;
            }

            await OnConfirm.InvokeAsync(new DeliveryCustomerSelection(finalCustomer, _zoneId, address, IsNew: isNew, WasUpdated: !isNew && changed));
        }
        finally
        {
            _saving = false;
        }
    }
}
