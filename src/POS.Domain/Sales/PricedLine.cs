namespace POS.Domain.Sales;

/// <summary>The numbers of one line that matter for totals.</summary>
public readonly record struct PricedLine(decimal Quantity, decimal UnitPrice, decimal Discount, decimal? TaxRatePercent = null);
