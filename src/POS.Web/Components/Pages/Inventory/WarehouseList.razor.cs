using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Commands.SetWarehouseActive;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;

namespace POS.Web.Components.Pages.Inventory;

public partial class WarehouseList
{
    private IReadOnlyList<WarehouseDto>? _warehouses;
    private IReadOnlyList<string> _errors = [];

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private WarehouseDto? _toggleTarget;

    private void AskToggle(WarehouseDto item) => _toggleTarget = item;

    private void CancelToggle() => _toggleTarget = null;

    private async Task ConfirmToggleAsync()
    {
        var target = _toggleTarget;
        _toggleTarget = null;
        if (target is not null)
        {
            await ToggleActiveAsync(target);
        }
    }

    private async Task ToggleActiveAsync(WarehouseDto warehouse)
    {
        var result = await Sender.Send(new SetWarehouseActiveCommand(warehouse.Id, !warehouse.IsActive));
        _errors = result.Errors;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new ListWarehousesQuery());
        _errors = result.IsSuccess ? _errors : result.Errors;
        _warehouses = result.Value;
    }
}
