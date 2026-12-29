using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Catalog.Lookups;

public partial class LookupFormCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public LookupFormModel Model { get; set; } = default!;
    [Parameter] public LookupKind Kind { get; set; }
    [Parameter] public IReadOnlyList<LookupRow> ParentOptions { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }
}
