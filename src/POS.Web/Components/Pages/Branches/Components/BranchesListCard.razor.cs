using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Branches;

namespace POS.Web.Components.Pages.Branches.Components;

public partial class BranchesListCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public IReadOnlyList<BranchDto> Branches { get; set; } = [];
    [Parameter] public EventCallback OnNewBranch { get; set; }
    [Parameter] public EventCallback<BranchDto> OnEditBranch { get; set; }
    [Parameter] public EventCallback<BranchDto> OnDeleteBranch { get; set; }
    [Parameter] public EventCallback<BranchDto> OnRegenerateKey { get; set; }
    [Parameter] public EventCallback<string> OnCopyKey { get; set; }
}
