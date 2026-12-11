using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Reports;
using POS.Application.Modules.Reports.Queries.BalancesReport;
using POS.Application.Modules.Reports.Queries.ProfitReport;
using POS.Application.Modules.Reports.Queries.SalesReport;
using POS.Application.Modules.Reports.Queries.StockReport;

namespace POS.Web.Components.Pages.Reports;

public enum ReportTab
{
    Sales,
    Profit,
    Stock,
    Balances,
}

public partial class ReportsPage
{
    private static readonly ReportTab[] Tabs = Enum.GetValues<ReportTab>();

    private SalesReportDto? _sales;
    private ProfitReportDto? _profit;
    private StockReportDto? _stock;
    private BalancesReportDto? _balances;
    private IReadOnlyList<string> _errors = [];
    private ReportTab _tab = ReportTab.Sales;
    private DateTime _from = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime _to = DateTime.Today;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private async Task SelectAsync(ReportTab tab)
    {
        _tab = tab;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        switch (_tab)
        {
            case ReportTab.Sales:
                var sales = await Sender.Send(new SalesReportQuery(_from, _to));
                _errors = sales.Errors;
                _sales = sales.Value;
                break;
            case ReportTab.Profit:
                var profit = await Sender.Send(new ProfitReportQuery(_from, _to));
                _errors = profit.Errors;
                _profit = profit.Value;
                break;
            case ReportTab.Stock:
                var stock = await Sender.Send(new StockReportQuery());
                _errors = stock.Errors;
                _stock = stock.Value;
                break;
            case ReportTab.Balances:
                var balances = await Sender.Send(new BalancesReportQuery());
                _errors = balances.Errors;
                _balances = balances.Value;
                break;
        }
    }
}
