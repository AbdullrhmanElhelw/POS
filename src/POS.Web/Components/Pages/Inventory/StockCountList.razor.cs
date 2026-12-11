using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Inventory.Counts;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;

namespace POS.Web.Components.Pages.Inventory;

public partial class StockCountList
{
    private IReadOnlyList<StockCountDto>? _counts;
    private IReadOnlyList<WarehouseDto> _warehouses = [];
    private IReadOnlyList<string> _errors = [];
    private int _warehouseId;
    private string? _note;
    private bool _busy;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var warehouses = await Sender.Send(new ListWarehousesQuery());
        _warehouses = warehouses.Value ?? [];
        var counts = await Sender.Send(new ListStockCountsQuery());
        _errors = counts.Errors;
        _counts = counts.Value ?? [];
    }

    private async Task StartAsync()
    {
        _busy = true;
        var result = await Sender.Send(new StartStockCountCommand(_warehouseId, _note));
        _busy = false;
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Navigation.NavigateTo($"inventory/counts/{result.Value}");
        }
    }
}
