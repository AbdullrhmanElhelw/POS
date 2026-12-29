using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;
using POS.Domain.Common;

namespace POS.Web.Components.Pages.Delivery;

public partial class DeliveryZonesPage
{
    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private IReadOnlyList<DeliveryZoneDto>? _zones;
    private IReadOnlyList<string> _errors = [];
    private int? _editId;
    private string _name = string.Empty;
    private decimal _fee;
    private bool _isActive = true;
    private bool _formOpen;
    private bool _saving;

    protected override async Task InitializeAsync() => _zones = await ExtendedPos.GetZonesAsync();

    private void OpenAdd()
    {
        CloseForm();
        _formOpen = true;
    }

    private void Edit(DeliveryZoneDto z)
    {
        _editId = z.Id;
        _name = z.Name;
        _fee = z.Fee;
        _isActive = z.IsActive;
        _errors = [];
        _formOpen = true;
    }

    private void CloseForm()
    {
        _editId = null;
        _name = string.Empty;
        _fee = 0;
        _isActive = true;
        _errors = [];
        _formOpen = false;
    }

    private async Task SaveAsync()
    {
        _saving = true;
        _errors = [];
        try
        {
            await ExtendedPos.SaveZoneAsync(_editId, _name, _fee, _isActive);
            Toasts.Success(L["Common.Saved"]);
            CloseForm();
            _zones = await ExtendedPos.GetZonesAsync();
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _saving = false;
        }
    }
}
