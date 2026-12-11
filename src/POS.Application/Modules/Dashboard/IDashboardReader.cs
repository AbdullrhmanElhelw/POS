namespace POS.Application.Modules.Dashboard;

/// <summary>Read-only figures for the dashboard, implemented by Infrastructure.</summary>
public interface IDashboardReader
{
    Task<DashboardSummaryDto> GetSummaryAsync(DateTime todayStartUtc, CancellationToken cancellationToken);
}
