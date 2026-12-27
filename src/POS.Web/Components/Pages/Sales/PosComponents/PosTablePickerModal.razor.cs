using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosTablePickerModal
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool IsOpen { get; set; }
    [Parameter, EditorRequired] public IReadOnlyList<TableSectionDto> Sections { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<RestaurantTableDto> Tables { get; set; } = [];
    [Parameter] public int SelectedSectionId { get; set; }
    [Parameter] public int SelectedTableId { get; set; }
    [Parameter] public EventCallback<int> OnSelectSection { get; set; }
    [Parameter] public EventCallback<int> OnSelectTable { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }

    private IReadOnlyList<RestaurantTableDto> VisibleTables =>
        Sections.Count == 0
            ? Tables
            : Tables.Where(t => t.SectionId == SelectedSectionId).ToList();

    private Task SelectSection(int sectionId) => OnSelectSection.InvokeAsync(sectionId);

    private Task HandleKeyDown(KeyboardEventArgs e) =>
        e.Key == "Escape" ? OnClose.InvokeAsync() : Task.CompletedTask;
}
