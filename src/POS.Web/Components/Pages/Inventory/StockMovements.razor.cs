using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockMovements;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;
using POS.Domain.Inventory;

namespace POS.Web.Components.Pages.Inventory;

public partial class StockMovements
{
    private PagedResult<StockMovementDto>? _page;
    private IReadOnlyList<WarehouseDto> _warehouses = [];
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private int _warehouseId;
    private StockMovementType? _type;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var warehouses = await Sender.Send(new ListWarehousesQuery());
        _warehouses = warehouses.Value ?? _warehouses;
        await LoadAsync();
    }

    private async Task SearchAsync()
    {
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task GoToPageAsync(int page)
    {
        _pageNumber = page;
        await LoadAsync();
    }

    private async Task ChangePageSizeAsync(int pageSize)
    {
        _pageSize = pageSize;
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchStockMovementsQuery
        {
            Term = _term,
            WarehouseId = _warehouseId > 0 ? _warehouseId : null,
            Type = _type,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
