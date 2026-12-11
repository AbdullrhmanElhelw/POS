using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Inventory.Stock.Queries.SearchStockBalances;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;

namespace POS.Web.Components.Pages.Inventory;

public partial class StockBalances
{
    private PagedResult<StockBalanceDto>? _page;
    private IReadOnlyList<WarehouseDto> _warehouses = [];
    private IReadOnlyList<string> _errors = [];

    private string? _term;
    private int _warehouseId;
    private bool _lowStockOnly;
    private StockBalanceSortField _sortField = StockBalanceSortField.Product;
    private bool _sortDescending;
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

    private async Task SortAsync(StockBalanceSortField field)
    {
        _sortDescending = field == _sortField && !_sortDescending;
        _sortField = field;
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
        var result = await Sender.Send(new SearchStockBalancesQuery
        {
            Term = _term,
            WarehouseId = _warehouseId > 0 ? _warehouseId : null,
            LowStockOnly = _lowStockOnly,
            SortBy = _sortField,
            SortDescending = _sortDescending,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _errors = result.Errors;
        _page = result.Value;
    }
}
