using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Catalog;

namespace POS.Web.Components.Pages.Branches.Components;

public partial class BranchModal
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool IsEdit { get; set; }
    [Parameter] public string Name { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> NameChanged { get; set; }
    [Parameter] public string Code { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> CodeChanged { get; set; }
    [Parameter] public PriceTier PriceTier { get; set; } = PriceTier.Tier1;
    [Parameter] public EventCallback<PriceTier> PriceTierChanged { get; set; }
    [Parameter] public bool IsActive { get; set; } = true;
    [Parameter] public EventCallback<bool> IsActiveChanged { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private Task OnTierChanged(ChangeEventArgs e) =>
        Enum.TryParse<PriceTier>(e.Value?.ToString(), out var tier) ? PriceTierChanged.InvokeAsync(tier) : Task.CompletedTask;
}
