using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;

namespace POS.Web.Components.Pages.Catalog.Lookups;

public partial class LookupGrid
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<LookupRow> Rows { get; set; } = [];
    [Parameter] public LookupKind Kind { get; set; }
    [Parameter] public bool CanManage { get; set; }
    [Parameter] public EventCallback<LookupRow> OnEdit { get; set; }
    [Parameter] public EventCallback<LookupRow> OnDelete { get; set; }
}
