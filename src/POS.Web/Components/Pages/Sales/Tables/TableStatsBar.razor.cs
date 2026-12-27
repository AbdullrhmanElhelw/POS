using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.Tables;

public partial class TableStatsBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public int TotalCount { get; set; }
    [Parameter] public int AvailableCount { get; set; }
    [Parameter] public int OccupiedCount { get; set; }
    [Parameter] public bool CanManage { get; set; }
    [Parameter] public TableSectionDto? SelectedSection { get; set; }
    [Parameter] public EventCallback<TableSectionDto> OnEditSection { get; set; }
}
