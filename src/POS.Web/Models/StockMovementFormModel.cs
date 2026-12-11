using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Domain.Inventory;

namespace POS.Web.Models;

public sealed class StockMovementFormModel
{
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public StockMovementType Type { get; set; } = StockMovementType.PurchaseReceipt;
    public decimal Quantity { get; set; }
    public string? Reference { get; set; }
    public string? Note { get; set; }

    public PostStockMovementCommand ToCommand() => new()
    {
        ProductId = ProductId,
        WarehouseId = WarehouseId,
        Type = Type,
        Quantity = Quantity,
        Reference = Reference,
        Note = Note,
    };
}
