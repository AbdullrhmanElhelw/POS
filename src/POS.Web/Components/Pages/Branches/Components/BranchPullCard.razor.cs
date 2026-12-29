using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Branches.Sync;
using POS.Domain.Catalog;

namespace POS.Web.Components.Pages.Branches.Components;

public partial class BranchPullCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public string? BranchDisplayName { get; set; }
    [Parameter] public PriceTier ActivePriceTier { get; set; } = PriceTier.Tier1;
    [Parameter] public DateTime? LastSyncedAtUtc { get; set; }
    [Parameter] public bool Pulling { get; set; }
    [Parameter] public BranchPullSummaryDto? LastSummary { get; set; }
    [Parameter] public EventCallback OnPull { get; set; }
}
