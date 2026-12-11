using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Inventory.Stock.Commands.TransferStock;

/// <summary>Moves stock between two local warehouses as one atomic operation.</summary>
public sealed record TransferStockCommand : ICommand, IRequirePermission
{
    public int ProductId { get; init; }
    public int FromWarehouseId { get; init; }
    public int ToWarehouseId { get; init; }
    public decimal Quantity { get; init; }
    public string? Note { get; init; }

    string IRequirePermission.Permission => Permissions.InventoryTransfer;
}
