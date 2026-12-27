using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.Tables;

public enum SectionFilterMode
{
    Section,
    Unassigned,
    All
}

public partial class TableSectionTabs
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<TableSectionDto> Sections { get; set; } = [];
    [Parameter] public SectionFilterMode FilterMode { get; set; } = SectionFilterMode.Section;
    [Parameter] public int? SelectedSectionId { get; set; }
    [Parameter] public int UnassignedCount { get; set; }
    [Parameter] public int TotalCount { get; set; }

    [Parameter] public EventCallback<int> OnSelectSection { get; set; }
    [Parameter] public EventCallback OnSelectUnassigned { get; set; }
    [Parameter] public EventCallback OnSelectAll { get; set; }
}
