using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock.Queries.SearchStockMovements;

/// <summary>The stock ledger, newest first.</summary>
public sealed record SearchStockMovementsQuery : IQuery<PagedResult<StockMovementDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public int? WarehouseId { get; init; }
    public StockMovementType? Type { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.InventoryView;
}
