using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportShiftsTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<ShiftReportRowDto> Shifts { get; set; } = [];
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
    [Parameter] public bool IsDailyMode { get; set; }
}
