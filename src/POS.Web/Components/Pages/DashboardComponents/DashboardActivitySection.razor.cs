using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Dashboard;

namespace POS.Web.Components.Pages.DashboardComponents;

public partial class DashboardActivitySection
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public DashboardSummaryDto Summary { get; set; } = default!;
    [Parameter] public bool IsDailyMode { get; set; }
}
