using POS.Domain.Common;

namespace POS.Domain.Sales;

public sealed class SalesReturnItem : Entity
{
    private SalesReturnItem()
    {
    }

    public int ProductId { get; private set; }

    public string ProductName { get; private set; } = string.Empty;

    public decimal Quantity { get; private set; }

    /// <summary>What the customer gets back for this line, after discounts and tax.</summary>
    public decimal Amount { get; private set; }

    /// <summary>True when the goods went back on the shelf; false when they were damaged and written off.</summary>
    public bool Restock { get; private set; }

    internal static SalesReturnItem Create(SaleItem item, decimal quantity, decimal amount, bool restock) => new()
    {
        ProductId = item.ProductId,
        ProductName = item.ProductName,
        Quantity = quantity,
        Amount = amount,
        Restock = restock,
    };
}
