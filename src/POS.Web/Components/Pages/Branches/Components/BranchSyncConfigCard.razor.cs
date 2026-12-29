using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Branches.Components;

public partial class BranchSyncConfigCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public string? HqUrl { get; set; }
    [Parameter] public EventCallback<string?> HqUrlChanged { get; set; }
    [Parameter] public string? BranchCode { get; set; }
    [Parameter] public EventCallback<string?> BranchCodeChanged { get; set; }
    [Parameter] public string? BranchSyncKey { get; set; }
    [Parameter] public EventCallback<string?> BranchSyncKeyChanged { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
}
