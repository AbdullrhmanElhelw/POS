namespace POS.Web.Models;

/// <summary>One line in the cashier's cart. The price is shown for the cashier; the server prices the sale again from the catalog.</summary>
public sealed class PosCartLine
{
    public int ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public string UnitSymbol { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public decimal Quantity { get; set; } = 1;
    public decimal Discount { get; set; }
    public decimal? TaxRatePercent { get; init; }
    public bool DiscountAllowed { get; init; } = true;
    public string? Note { get; set; }

    public PosCartLine Copy() => new()
    {
        ProductId = ProductId,
        Name = Name,
        Sku = Sku,
        UnitSymbol = UnitSymbol,
        UnitPrice = UnitPrice,
        Quantity = Quantity,
        Discount = Discount,
        TaxRatePercent = TaxRatePercent,
        DiscountAllowed = DiscountAllowed,
        Note = Note,
    };
}
