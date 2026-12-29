using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Dashboard;
using POS.Web.Components.Shared;

namespace POS.Web.Components.Pages.DashboardComponents;

public partial class DashboardChartsSection
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public DashboardSummaryDto Summary { get; set; } = default!;
    [Parameter, EditorRequired] public IReadOnlyList<ChartPoint> Trend { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<DonutSlice> Payments { get; set; } = [];
}
