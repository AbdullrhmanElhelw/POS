using POS.Domain.Common;

namespace POS.Domain.Purchasing;

public sealed class GoodsReceiptItem : Entity
{
    private GoodsReceiptItem()
    {
    }

    public int ProductId { get; private set; }

    public decimal Quantity { get; private set; }

    /// <summary>The cost at the time of receiving. Later price changes never alter it.</summary>
    public decimal UnitCost { get; private set; }

    public decimal LineTotal => Quantity * UnitCost;

    internal static GoodsReceiptItem From(GoodsReceiptLine line) =>
        new() { ProductId = line.ProductId, Quantity = line.Quantity, UnitCost = line.UnitCost };
}
