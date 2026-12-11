namespace POS.Application.Modules.Dashboard;

/// <summary>Net sales (after returns) for one local day.</summary>
public sealed record DailySalesPointDto(DateTime Date, decimal NetSales, int Invoices);
