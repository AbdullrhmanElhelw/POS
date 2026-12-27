using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.Tables;

public partial class BulkTablesForm
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<TableSectionDto> Sections { get; set; } = [];
    [Parameter] public int InitialSectionId { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback<(int SectionId, int Count, string Prefix, int Capacity)> OnSubmit { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private int SectionId { get; set; }
    private int Count { get; set; } = 5;
    private string Prefix { get; set; } = "T-";
    private int Capacity { get; set; } = 4;

    protected override void OnParametersSet()
    {
        if (SectionId == 0 && InitialSectionId > 0)
        {
            SectionId = InitialSectionId;
        }
        else if (SectionId == 0 && Sections.Count > 0)
        {
            SectionId = Sections[0].Id;
        }
    }

    private Task HandleSubmit() => OnSubmit.InvokeAsync((SectionId, Count, Prefix, Capacity));
}
