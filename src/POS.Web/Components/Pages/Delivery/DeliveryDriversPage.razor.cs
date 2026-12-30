using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;
using POS.Domain.Common;

namespace POS.Web.Components.Pages.Delivery;

public partial class DeliveryDriversPage
{
    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private IReadOnlyList<DeliveryDriverDto>? _drivers;
    private IReadOnlyList<string> _errors = [];
    private int? _editId;
    private string _name = string.Empty;
    private string? _phone;
    private bool _isActive = true;
    private bool _formOpen;
    private bool _saving;

    protected override async Task InitializeAsync() => _drivers = await ExtendedPos.GetDriversAsync();

    private void OpenAdd()
    {
        CloseForm();
        _formOpen = true;
    }

    private void Edit(DeliveryDriverDto d)
    {
        _editId = d.Id;
        _name = d.Name;
        _phone = d.Phone;
        _isActive = d.IsActive;
        _errors = [];
        _formOpen = true;
    }

    private void CloseForm()
    {
        _editId = null;
        _name = string.Empty;
        _phone = null;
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
            await ExtendedPos.SaveDriverAsync(_editId, _name, _phone, _isActive);
            Toasts.Success(L["Common.Saved"]);
            CloseForm();
            _drivers = await ExtendedPos.GetDriversAsync();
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

    private DeliveryDriverDto? _deleteTarget;

    private void AskDelete(DeliveryDriverDto driver) => _deleteTarget = driver;

    private void CancelDelete() => _deleteTarget = null;

    private async Task ConfirmDeleteAsync()
    {
        var target = _deleteTarget;
        _deleteTarget = null;
        if (target is null)
        {
            return;
        }

        if (await ExtendedPos.DeleteDriverAsync(target.Id))
        {
            _errors = [];
            Toasts.Success(L["Common.Deleted"]);
            _drivers = await ExtendedPos.GetDriversAsync();
        }
        else
        {
            _errors = ["Delivery.DriverInUse"];
            Toasts.Error(L["Delivery.DriverInUse"]);
        }
    }
}
