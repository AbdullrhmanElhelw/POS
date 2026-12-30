using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;

namespace POS.Web.Components.Shared;

/// <summary>Shows culture-neutral error codes from the application layer as localized messages.</summary>
public partial class ErrorList
{
    private ElementReference _box;
    private IReadOnlyList<string>? _lastScrolledErrors;

    [Parameter]
    public IReadOnlyList<string> Errors { get; set; } = [];

    /// <summary>Replaces the default heading when the page can say it more plainly.</summary>
    [Parameter]
    public string? Title { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private IJSRuntime Js { get; set; } = default!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Errors.Count > 0 && !ReferenceEquals(_lastScrolledErrors, Errors))
        {
            _lastScrolledErrors = Errors;
            try
            {
                await Js.InvokeVoidAsync("posScrollIntoView", _box);
            }
            catch (JSException)
            {
                // Ignore during prerender or disconnected circuit.
            }
        }
        else if (Errors.Count == 0)
        {
            _lastScrolledErrors = null;
        }
    }

    /// <summary>A code may carry details after "|" (for example the product and warehouse of a stock error); they fill the translated text.</summary>
    private string Translate(string error)
    {
        var parts = error.Split('|');
        return parts.Length == 1 ? L[error] : string.Format(L[parts[0]].Value, parts[1..].Cast<object>().ToArray());
    }
}
