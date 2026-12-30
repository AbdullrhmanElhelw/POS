using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Dashboard;
using POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;
using POS.Web.Components.Shared;

namespace POS.Web.Components.Pages;

public partial class Dashboard
{
    private static readonly string[] PaymentColors = ["#F07863", "#9CC7DB", "#202A44"];

    private DashboardSummaryDto? _summary;
    private IReadOnlyList<ChartPoint> _trend = [];
    private IReadOnlyList<DonutSlice> _payments = [];
    private IReadOnlyList<string> _errors = [];
    private bool _needsSetup;
    private bool _isDailyMode;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var settings = (await Sender.Send(new POS.Application.Modules.Settings.Queries.GetBusinessSettings.GetBusinessSettingsQuery(), LifetimeToken)).Value;
        _needsSetup = settings is not null && settings.BusinessName == "نقطة البيع";
        _isDailyMode = settings?.WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        var result = await Sender.Send(new GetDashboardSummaryQuery(), LifetimeToken);
        _errors = result.IsSuccess ? [] : result.Errors;
        _summary = result.Value;
        if (_summary is null)
        {
            return;
        }

        _trend = _summary.SalesTrend
            .Select(p => new ChartPoint(p.Date.ToString("ddd"), p.NetSales, $"{p.Date:d}: {Money(p.NetSales)} ({p.Invoices})"))
            .ToList();
        _payments = _summary.PaymentMethods
            .Select((p, index) => new DonutSlice(L[$"Dash.Method.{p.Method}"], p.Amount, PaymentColors[index % PaymentColors.Length]))
            .ToList();
    }

}
