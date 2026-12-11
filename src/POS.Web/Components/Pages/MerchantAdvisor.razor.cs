using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Dashboard;
using POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;
using POS.Web.Components.Shared;

namespace POS.Web.Components.Pages;

public partial class MerchantAdvisor
{
    private DashboardSummaryDto? _summary;
    private IReadOnlyList<ChartPoint> _trend = [];
    private IReadOnlyList<string> _errors = [];

    private decimal? TrendChangePercent
    {
        get
        {
            if (_summary is null || _summary.SalesTrend.Count < 7)
            {
                return null;
            }

            var earlier = _summary.SalesTrend.Take(3).Sum(point => point.NetSales);
            var recent = _summary.SalesTrend.Skip(4).Take(3).Sum(point => point.NetSales);
            return earlier == 0 ? null : (recent - earlier) / Math.Abs(earlier) * 100m;
        }
    }

    private bool RecentTrendHasSales => _summary is not null && _summary.SalesTrend.Skip(4).Take(3).Any(point => point.Invoices > 0);
    private bool EarlierTrendHasSales => _summary is not null && _summary.SalesTrend.Take(3).Any(point => point.Invoices > 0);

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var result = await Sender.Send(new GetDashboardSummaryQuery());
        _errors = result.IsSuccess ? [] : result.Errors;
        _summary = result.Value;
        if (_summary is null)
        {
            return;
        }

        _trend = _summary.SalesTrend
            .Select(point => new ChartPoint(point.Date.ToString("ddd"), point.NetSales, $"{point.Date:d}: {Money(point.NetSales)} ({point.Invoices})"))
            .ToList();
    }
}
