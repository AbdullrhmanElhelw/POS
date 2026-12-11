using POS.Application.Modules.Inventory.Stock.Commands.TransferStock;

namespace POS.Web.Models;

public sealed class StockTransferFormModel
{
    public int ProductId { get; set; }
    public int FromWarehouseId { get; set; }
    public int ToWarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public string? Note { get; set; }

    public TransferStockCommand ToCommand() => new()
    {
        ProductId = ProductId,
        FromWarehouseId = FromWarehouseId,
        ToWarehouseId = ToWarehouseId,
        Quantity = Quantity,
        Note = Note,
    };
}
