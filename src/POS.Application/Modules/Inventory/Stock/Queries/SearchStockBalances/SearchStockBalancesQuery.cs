using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Stock.Queries.SearchStockBalances;

public sealed record SearchStockBalancesQuery : IQuery<PagedResult<StockBalanceDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public int? WarehouseId { get; init; }
    public bool LowStockOnly { get; init; }
    public StockBalanceSortField SortBy { get; init; } = StockBalanceSortField.Product;
    public bool SortDescending { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.InventoryView;
}
