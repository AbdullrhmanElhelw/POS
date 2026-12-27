using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.Tables;

public partial class TableForm
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<TableSectionDto> Sections { get; set; } = [];
    [Parameter] public bool IsEditing { get; set; }
    [Parameter] public int? InitialSectionId { get; set; }
    [Parameter] public string InitialName { get; set; } = string.Empty;
    [Parameter] public string InitialCode { get; set; } = string.Empty;
    [Parameter] public int InitialCapacity { get; set; } = 4;
    [Parameter] public bool InitialIsActive { get; set; } = true;
    [Parameter] public bool Saving { get; set; }

    [Parameter] public EventCallback<(int? SectionId, string Name, string Code, int Capacity, bool IsActive)> OnSubmit { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private int? SectionId { get; set; }
    private string Name { get; set; } = string.Empty;
    private string Code { get; set; } = string.Empty;
    private int Capacity { get; set; } = 4;
    private bool IsActive { get; set; } = true;

    protected override void OnParametersSet()
    {
        SectionId = InitialSectionId;
        Name = InitialName;
        Code = InitialCode;
        Capacity = InitialCapacity;
        IsActive = InitialIsActive;
    }

    private Task HandleSubmit() => OnSubmit.InvokeAsync((SectionId, Name, Code, Capacity, IsActive));
}
