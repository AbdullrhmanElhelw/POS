using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Sales.Tables;

public partial class TableSectionForm
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool IsEditing { get; set; }
    [Parameter] public string InitialName { get; set; } = string.Empty;
    [Parameter] public int InitialDisplayOrder { get; set; } = 1;
    [Parameter] public bool InitialIsActive { get; set; } = true;
    [Parameter] public bool Saving { get; set; }

    [Parameter] public EventCallback<(string Name, int DisplayOrder, bool IsActive)> OnSubmit { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private string Name { get; set; } = string.Empty;
    private int DisplayOrder { get; set; } = 1;
    private bool IsActive { get; set; } = true;

    protected override void OnParametersSet()
    {
        Name = InitialName;
        DisplayOrder = InitialDisplayOrder;
        IsActive = InitialIsActive;
    }

    private Task HandleSubmit() => OnSubmit.InvokeAsync((Name, DisplayOrder, IsActive));
}
