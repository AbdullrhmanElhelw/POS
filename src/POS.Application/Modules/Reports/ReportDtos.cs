namespace POS.Application.Modules.Reports;

public sealed record DailySalesDto(DateTime Date, int InvoiceCount, decimal Total);

public sealed record TopProductDto(string ProductName, string Sku, decimal Quantity, decimal Revenue);

public sealed record SalesReportDto(
    DateTime From,
    DateTime To,
    int InvoiceCount,
    decimal GrossSales,
    decimal Returns,
    decimal Tax,
    decimal CashReceived,
    decimal CardReceived,
    decimal CreditSold,
    IReadOnlyList<DailySalesDto> Daily,
    IReadOnlyList<TopProductDto> TopProducts)
{
    public decimal NetSales => GrossSales - Returns;
}

/// <summary>Profit for a period. Revenue excludes tax and returned goods; cost is what the sold goods cost when they were sold.</summary>
public sealed record ProfitReportDto(DateTime From, DateTime To, decimal Revenue, decimal CostOfGoods, decimal Expenses)
{
    public decimal GrossProfit => Revenue - CostOfGoods;

    public decimal NetProfit => GrossProfit - Expenses;

    public decimal MarginPercent => Revenue == 0 ? 0 : decimal.Round(GrossProfit / Revenue * 100m, 1);
}

public sealed record StockValueDto(string ProductName, string Sku, decimal Quantity, decimal UnitCost, decimal Value, decimal MinimumStock)
{
    public bool IsLow => Quantity <= MinimumStock;
}

public sealed record StockReportDto(IReadOnlyList<StockValueDto> Items, decimal TotalCostValue);

public sealed record BalanceLineDto(string Name, decimal Amount);

public sealed record BalancesReportDto(
    decimal Receivables, decimal Payables, IReadOnlyList<BalanceLineDto> TopDebtors, IReadOnlyList<BalanceLineDto> TopCreditors);
