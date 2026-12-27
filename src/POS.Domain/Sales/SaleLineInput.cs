namespace POS.Domain.Sales;

/// <summary>A line as the cashier sold it. Name, SKU, unit and cost are copied so the invoice never changes later.</summary>
public sealed record SaleLineInput(
    int ProductId, string ProductName, string Sku, string UnitSymbol, decimal Quantity, decimal UnitPrice, decimal UnitCost, decimal Discount, decimal? TaxRatePercent = null, string? Note = null);
