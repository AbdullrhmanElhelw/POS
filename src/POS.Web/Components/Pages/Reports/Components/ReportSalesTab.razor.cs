using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Reports;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportSalesTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public FilteredSalesReportDto FilteredSales { get; set; } = default!;
    [Parameter] public SalesReportDto? Sales { get; set; }
    [Parameter] public bool ShowAllCashierDetails { get; set; }
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
}
