namespace POS.Application.Modules.Reports;

/// <summary>Read-only report queries, implemented by Infrastructure. Dates are local calendar days; both ends are included.</summary>
public interface IReportsRepository
{
    Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to, CancellationToken cancellationToken);

    Task<ProfitReportDto> GetProfitReportAsync(DateTime from, DateTime to, CancellationToken cancellationToken);

    Task<StockReportDto> GetStockReportAsync(CancellationToken cancellationToken);

    Task<BalancesReportDto> GetBalancesReportAsync(CancellationToken cancellationToken);
}
