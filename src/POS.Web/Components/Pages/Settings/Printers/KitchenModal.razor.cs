using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Printing;

namespace POS.Web.Components.Pages.Settings.Printers;

public partial class KitchenModal
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool IsEdit { get; set; }
    [Parameter] public string Name { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> NameChanged { get; set; }
    [Parameter] public int? PrinterId { get; set; }
    [Parameter] public EventCallback<int?> PrinterIdChanged { get; set; }
    [Parameter] public bool IsActive { get; set; } = true;
    [Parameter] public EventCallback<bool> IsActiveChanged { get; set; }
    [Parameter, EditorRequired] public ISet<int> SelectedCategoryIds { get; set; } = new HashSet<int>();
    [Parameter, EditorRequired] public IReadOnlyList<KitchenPrinterDto> Printers { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<LookupItem> Categories { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private Task OnPrinterChanged(ChangeEventArgs e)
    {
        var id = int.TryParse(e.Value?.ToString(), out var p) && p > 0 ? p : (int?)null;
        return PrinterIdChanged.InvokeAsync(id);
    }

    private void ToggleCategory(int categoryId, bool isChecked)
    {
        if (isChecked) SelectedCategoryIds.Add(categoryId);
        else SelectedCategoryIds.Remove(categoryId);
    }
}
