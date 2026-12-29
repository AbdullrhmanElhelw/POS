using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Reports;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportProfitTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public ProfitReportDto Profit { get; set; } = default!;
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
}
