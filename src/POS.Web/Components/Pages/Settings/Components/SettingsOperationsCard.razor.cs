using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Settings.Components;

public partial class SettingsOperationsCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public int DefaultKitchenPrepMinutes { get; set; } = 20;
    [Parameter] public EventCallback<int> DefaultKitchenPrepMinutesChanged { get; set; }

    [Parameter] public string CustomerReceiptLang { get; set; } = "ar";
    [Parameter] public EventCallback<string> CustomerReceiptLangChanged { get; set; }

    [Parameter] public string KitchenReceiptLang { get; set; } = "ar";
    [Parameter] public EventCallback<string> KitchenReceiptLangChanged { get; set; }

    [Parameter] public bool PrintOrderAfterVoid { get; set; }
    [Parameter] public EventCallback<bool> PrintOrderAfterVoidChanged { get; set; }

    [Parameter] public bool PrintSummaryAfterClose { get; set; } = true;
    [Parameter] public EventCallback<bool> PrintSummaryAfterCloseChanged { get; set; }

    [Parameter] public bool DeliveryMandatoryCollection { get; set; }
    [Parameter] public EventCallback<bool> DeliveryMandatoryCollectionChanged { get; set; }

    private Task OnPrepMinutesChanged(ChangeEventArgs e)
    {
        var minutes = int.TryParse(e.Value?.ToString(), out var parsed) ? Math.Clamp(parsed, 1, 240) : 20;
        return DefaultKitchenPrepMinutesChanged.InvokeAsync(minutes);
    }
}
