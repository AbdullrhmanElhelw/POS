using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;

/// <summary>A manual stock change: opening balance, purchase receipt or return, or an adjustment.</summary>
public sealed record PostStockMovementCommand : ICommand, IRequirePermission
{
    /// <summary>Movement types a person may post by hand. The others are created by sales and transfers.</summary>
    public static readonly IReadOnlyList<StockMovementType> ManualTypes =
    [
        StockMovementType.OpeningBalance,
        StockMovementType.PurchaseReceipt,
        StockMovementType.PurchaseReturn,
        StockMovementType.PositiveAdjustment,
        StockMovementType.NegativeAdjustment,
    ];

    public int ProductId { get; init; }
    public int WarehouseId { get; init; }
    public StockMovementType Type { get; init; } = StockMovementType.PurchaseReceipt;
    public decimal Quantity { get; init; }
    public string? Reference { get; init; }
    public string? Note { get; init; }

    string IRequirePermission.Permission => Permissions.InventoryAdjust;
}
