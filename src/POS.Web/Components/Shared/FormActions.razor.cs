using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

/// <summary>The save and cancel buttons at the foot of a form, with a spinner while saving.</summary>
public partial class FormActions
{
    [Parameter]
    public bool Saving { get; set; }

    [Parameter]
    public string? SaveText { get; set; }

    [Parameter]
    public string? CancelHref { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
