using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Reports;
using POS.Application.Modules.Reports.Queries.BalancesReport;
using POS.Application.Modules.Reports.Queries.ProfitReport;
using POS.Application.Modules.Reports.Queries.SalesReport;
using POS.Application.Modules.Reports.Queries.StockReport;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Reports;

public enum ReportTab
{
    Sales,
    EndOfDay,
    Purchases,
    Customers,
    Shifts,
    DeliveryZones,
    VoidsReturns,
    Profit,
    Stock,
    Balances,
}

public partial class ReportsPage
{
    private static readonly ReportTab[] Tabs = Enum.GetValues<ReportTab>();

    private SalesReportDto? _sales;
    private FilteredSalesReportDto? _filteredSales;
    private FilteredSalesReportDto? _endOfDay;
    private PurchasesReportDto? _purchases;
    private IReadOnlyList<CustomerReportRowDto>? _customersReport;
    private IReadOnlyList<ShiftReportRowDto>? _shiftsReport;
    private IReadOnlyList<DeliveryZoneReportRowDto>? _zonesReport;
    private VoidsReturnsReportDto? _voidsReturns;
    private IReadOnlyList<CashierUserOptionDto> _users = [];
    private ProfitReportDto? _profit;
    private StockReportDto? _stock;
    private BalancesReportDto? _balances;
    private IReadOnlyList<string> _errors = [];
    private ReportTab _tab = ReportTab.Sales;
    private DateTime _from = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime _to = DateTime.Today;
    private DateTime _day = DateTime.Today;
    private string _selectedUserId = string.Empty;
    private bool _isDailyMode;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private POS.Application.Modules.Sales.ISalesSettings SalesSettings { get; set; } = default!;

    [Inject]
    private IExtendedPosService ExtendedPos { get; set; } = default!;

    [Inject]
    private IJSRuntime Js { get; set; } = default!;

    private Guid? SelectedUserGuid => Guid.TryParse(_selectedUserId, out var id) ? id : null;

    protected override async Task InitializeAsync()
    {
        _isDailyMode = (await SalesSettings.GetAsync(CancellationToken.None)).WorkMode == POS.Domain.Settings.WorkMode.DailyClose;
        _users = await ExtendedPos.GetCashierUsersAsync();
        await LoadAsync();
    }

    private async Task SelectAsync(ReportTab tab)
    {
        _tab = tab;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var fromDate = DateOnly.FromDateTime(_from);
        var toDate = DateOnly.FromDateTime(_to);
        var dayDate = DateOnly.FromDateTime(_day);
        var uid = SelectedUserGuid;

        switch (_tab)
        {
            case ReportTab.Sales:
                _filteredSales = await ExtendedPos.GetFilteredSalesReportAsync(fromDate, toDate, uid);
                var sales = await Sender.Send(new SalesReportQuery(_from, _to));
                _errors = sales.Errors;
                _sales = sales.Value;
                break;
            case ReportTab.EndOfDay:
                _endOfDay = await ExtendedPos.GetFilteredSalesReportAsync(dayDate, dayDate, uid);
                _errors = [];
                break;
            case ReportTab.Purchases:
                _purchases = await ExtendedPos.GetPurchasesReportAsync(fromDate, toDate);
                _errors = [];
                break;
            case ReportTab.Customers:
                _customersReport = await ExtendedPos.GetCustomersReportAsync(fromDate, toDate);
                _errors = [];
                break;
            case ReportTab.Shifts:
                _shiftsReport = await ExtendedPos.GetShiftsReportAsync(fromDate, toDate, uid);
                _errors = [];
                break;
            case ReportTab.DeliveryZones:
                _zonesReport = await ExtendedPos.GetDeliveryZonesReportAsync(fromDate, toDate);
                _errors = [];
                break;
            case ReportTab.VoidsReturns:
                _voidsReturns = await ExtendedPos.GetVoidsAndReturnsReportAsync(fromDate, toDate, uid);
                _errors = [];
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

    private async Task PrintEndOfDayAsync() => await Js.InvokeVoidAsync("window.print");
}
