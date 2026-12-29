using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;

namespace POS.Web.Components.Pages.Catalog.Lookups;

public enum LookupFormMode
{
    None,
    Single,
    Bulk,
    Excel
}

public partial class LookupTabsBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<LookupKind> Kinds { get; set; } = [];
    [Parameter] public LookupKind ActiveKind { get; set; }
    [Parameter] public LookupFormMode ActiveMode { get; set; }
    [Parameter] public string SearchTerm { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> SearchTermChanged { get; set; }
    [Parameter] public bool CanManage { get; set; }
    [Parameter] public EventCallback<LookupKind> OnSelectKind { get; set; }
    [Parameter] public EventCallback<LookupFormMode> OnSelectMode { get; set; }

    private Task OnSearchInput(ChangeEventArgs e) => SearchTermChanged.InvokeAsync(e.Value?.ToString() ?? string.Empty);
}
