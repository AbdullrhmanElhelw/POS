using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Inventory.Components;

public partial class StockCountFilterBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public string FilterTerm { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> FilterTermChanged { get; set; }
    [Parameter] public bool Posted { get; set; }
    [Parameter] public EventCallback<string> OnQuickScan { get; set; }

    private Task OnFilterInput(ChangeEventArgs e) => FilterTermChanged.InvokeAsync(e.Value?.ToString() ?? string.Empty);
}
