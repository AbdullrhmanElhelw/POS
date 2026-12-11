using POS.Domain.Common;

namespace POS.Domain.Inventory;

/// <summary>One product in a physical count: what the system expected and what was actually counted.</summary>
public sealed class StockCountLine : Entity
{
    private StockCountLine()
    {
    }

    public int ProductId { get; private set; }

    /// <summary>Quantity the system showed when the count started.</summary>
    public decimal SystemQuantity { get; private set; }

    /// <summary>Null until the product has been counted.</summary>
    public decimal? CountedQuantity { get; private set; }

    /// <summary>The adjustment that was posted to stock. Null until the count is posted.</summary>
    public decimal? PostedDifference { get; private set; }

    public decimal? Difference => CountedQuantity - SystemQuantity;

    internal static StockCountLine Create(int productId, decimal systemQuantity) =>
        new() { ProductId = productId, SystemQuantity = systemQuantity };

    internal void SetCounted(decimal? counted)
    {
        if (counted < 0)
        {
            throw new DomainException(InventoryErrors.QuantityInvalid);
        }

        CountedQuantity = counted;
        MarkUpdated();
    }

    internal void MarkPosted(decimal difference)
    {
        PostedDifference = difference;
        MarkUpdated();
    }
}
