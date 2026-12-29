using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportEndOfDayTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public FilteredSalesReportDto EndOfDay { get; set; } = default!;
    [Parameter] public DateTime Day { get; set; }
}
