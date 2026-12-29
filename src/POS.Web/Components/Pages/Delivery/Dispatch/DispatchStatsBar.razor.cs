using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Delivery.Dispatch;

public partial class DispatchStatsBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public int PendingCount { get; set; }
    [Parameter] public int AssignedCount { get; set; }
    [Parameter] public string SearchTerm { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> SearchTermChanged { get; set; }

    private Task OnSearchInput(ChangeEventArgs e) => SearchTermChanged.InvokeAsync(e.Value?.ToString() ?? string.Empty);
}
