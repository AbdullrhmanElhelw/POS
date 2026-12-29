using POS.Domain.Common;

namespace POS.Domain.Sales;

public sealed class SaleItem : Entity
{
    private SaleItem()
    {
    }

    public int ProductId { get; private set; }

    public string ProductName { get; private set; } = string.Empty;

    public string Sku { get; private set; } = string.Empty;

    public string UnitSymbol { get; private set; } = string.Empty;

    public decimal Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    /// <summary>Purchase cost at the time of sale, kept so profit reports stay correct when costs change later.</summary>
    public decimal UnitCost { get; private set; }

    public decimal Discount { get; private set; }

    /// <summary>Tax rate fixed for this product when sold, or null when the invoice rate applied.</summary>
    public decimal? TaxRatePercent { get; private set; }

    public string? Note { get; private set; }

    public decimal ReturnedQuantity { get; private set; }

    /// <summary>Money already given back for this line.</summary>
    public decimal ReturnedAmount { get; private set; }

    public decimal VoidedQuantity { get; private set; }

    public decimal VoidedAmount { get; private set; }

    public decimal RemainingQuantity => Quantity - ReturnedQuantity - VoidedQuantity;

    public decimal LineTotal => decimal.Round(Quantity * UnitPrice - Discount, 2, MidpointRounding.AwayFromZero);

    internal decimal VoidQuantity(decimal quantity, decimal netValue)
    {
        if (quantity <= 0 || quantity > RemainingQuantity)
        {
            throw new DomainException(SalesErrors.ReturnQuantityExceeded);
        }

        var remainingValue = netValue - ReturnedAmount - VoidedAmount;
        var amount = quantity == RemainingQuantity
            ? remainingValue
            : decimal.Round(netValue * quantity / Quantity, 2, MidpointRounding.AwayFromZero);

        VoidedQuantity += quantity;
        VoidedAmount += amount;
        MarkUpdated();
        return amount;
    }

    /// <summary>Takes back <paramref name="quantity"/> and returns the money owed for it. The last unit gets whatever is left, so rounding never loses a cent.</summary>
    internal decimal TakeBack(decimal quantity, decimal netValue)
    {
        if (quantity <= 0 || quantity > RemainingQuantity)
        {
            throw new DomainException(SalesErrors.ReturnQuantityExceeded);
        }

        var amount = quantity == RemainingQuantity
            ? netValue - ReturnedAmount
            : decimal.Round(netValue * quantity / Quantity, 2, MidpointRounding.AwayFromZero);
        ReturnedQuantity += quantity;
        ReturnedAmount += amount;
        return amount;
    }

    internal static SaleItem Create(SaleLineInput line)
    {
        if (line.Quantity <= 0)
        {
            throw new DomainException(SalesErrors.QuantityInvalid);
        }

        if (line.UnitPrice < 0 || line.UnitCost < 0)
        {
            throw new DomainException(SalesErrors.PriceInvalid);
        }

        if (line.Discount < 0 || line.Discount > line.Quantity * line.UnitPrice)
        {
            throw new DomainException(SalesErrors.LineDiscountInvalid);
        }

        return new SaleItem
        {
            ProductId = line.ProductId,
            ProductName = line.ProductName,
            Sku = line.Sku,
            UnitSymbol = line.UnitSymbol,
            Quantity = line.Quantity,
            UnitPrice = line.UnitPrice,
            UnitCost = line.UnitCost,
            Discount = line.Discount,
            TaxRatePercent = line.TaxRatePercent,
            Note = string.IsNullOrWhiteSpace(line.Note) ? null : line.Note.Trim(),
        };
    }
}
