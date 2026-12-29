using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace POS.Web.Components.Shared;

public partial class QuickBarcodeInput
{
    private string _term = string.Empty;

    [Parameter] public string Placeholder { get; set; } = string.Empty;
    [Parameter] public string ButtonText { get; set; } = "+";
    [Parameter] public EventCallback<string> OnScan { get; set; }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            await SubmitAsync();
        }
    }

    private async Task SubmitAsync()
    {
        var q = _term.Trim();
        if (string.IsNullOrEmpty(q)) return;
        _term = string.Empty;
        await OnScan.InvokeAsync(q);
    }
}
