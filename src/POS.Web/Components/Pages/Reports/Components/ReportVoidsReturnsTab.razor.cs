using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Reports.Components;

public partial class ReportVoidsReturnsTab
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public VoidsReturnsReportDto Data { get; set; } = default!;
    [Parameter, EditorRequired] public Func<decimal?, string> FormatMoney { get; set; } = default!;
}
