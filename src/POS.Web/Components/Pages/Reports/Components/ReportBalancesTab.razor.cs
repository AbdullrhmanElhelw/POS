using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Reports;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportBalancesTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public BalancesReportDto Balances { get; set; } = default!;
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
}
