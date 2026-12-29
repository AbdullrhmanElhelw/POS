using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Commands.CreateCustomer;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosDeliveryCustomerBox
{
    private string _query = string.Empty;
    private bool _quickAddOpen;
    private string _newName = string.Empty;
    private string? _newPhone;
    private string? _newAddress;
    private string? _error;
    private bool _saving;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<CustomerDto> Customers { get; set; } = [];
    [Parameter] public int CustomerId { get; set; }
    [Parameter] public EventCallback<int> CustomerIdChanged { get; set; }
    [Parameter] public string? DeliveryAddress { get; set; }
    [Parameter] public EventCallback<string?> DeliveryAddressChanged { get; set; }
    [Parameter] public EventCallback<CustomerDto> OnCustomerCreated { get; set; }

    private CustomerDto? SelectedCustomer => CustomerId > 0 ? Customers.FirstOrDefault(c => c.Id == CustomerId) : null;

    private IReadOnlyList<CustomerDto> Matches
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_query))
            {
                return [];
            }

            var q = _query.Trim();
            return Customers
                .Where(c =>
                    (!string.IsNullOrWhiteSpace(c.Phone) && c.Phone.Contains(q, StringComparison.OrdinalIgnoreCase))
                    || c.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
                .Take(6)
                .ToList();
        }
    }

    private async Task OnQueryInputAsync(ChangeEventArgs e)
    {
        _query = e.Value?.ToString() ?? string.Empty;
        _quickAddOpen = false;
        _error = null;

        var trimmed = _query.Trim();
        if (trimmed.Length >= 7)
        {
            var exactPhone = Customers.FirstOrDefault(c =>
                !string.IsNullOrWhiteSpace(c.Phone)
                && c.Phone.Trim().Equals(trimmed, StringComparison.OrdinalIgnoreCase));
            if (exactPhone is not null)
            {
                await SelectCustomerAsync(exactPhone);
            }
        }
    }

    private async Task SelectCustomerAsync(CustomerDto customer)
    {
        _query = string.Empty;
        _quickAddOpen = false;
        _error = null;
        await CustomerIdChanged.InvokeAsync(customer.Id);
        if (!string.IsNullOrWhiteSpace(customer.Address))
        {
            await DeliveryAddressChanged.InvokeAsync(customer.Address);
        }
    }

    private async Task ClearSelectionAsync()
    {
        _query = string.Empty;
        _quickAddOpen = false;
        await CustomerIdChanged.InvokeAsync(0);
    }

    private void OpenQuickAdd()
    {
        var q = _query.Trim();
        var looksLikePhone = q.Any(char.IsDigit);
        _newPhone = looksLikePhone ? q : null;
        _newName = looksLikePhone ? string.Empty : q;
        _newAddress = DeliveryAddress;
        _error = null;
        _quickAddOpen = true;
    }

    private async Task SaveQuickCustomerAsync()
    {
        if (string.IsNullOrWhiteSpace(_newName))
        {
            _error = L["Customers.Field.Name"];
            return;
        }

        _saving = true;
        _error = null;
        try
        {
            var result = await Sender.Send(new CreateCustomerCommand
            {
                Name = _newName.Trim(),
                Phone = string.IsNullOrWhiteSpace(_newPhone) ? null : _newPhone.Trim(),
                Address = string.IsNullOrWhiteSpace(_newAddress) ? null : _newAddress.Trim(),
            });

            if (!result.IsSuccess)
            {
                _error = string.Join(" ", result.Errors.Select(err => L[err].Value));
                return;
            }

            var created = new CustomerDto(
                result.Value,
                _newName.Trim(),
                string.IsNullOrWhiteSpace(_newPhone) ? null : _newPhone.Trim(),
                null,
                string.IsNullOrWhiteSpace(_newAddress) ? null : _newAddress.Trim(),
                null,
                null,
                0m,
                true,
                0m);

            await OnCustomerCreated.InvokeAsync(created);
            await SelectCustomerAsync(created);
        }
        finally
        {
            _saving = false;
        }
    }
}
