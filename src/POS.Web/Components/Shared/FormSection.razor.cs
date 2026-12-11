using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>One titled group of fields inside a form: a heading and hint on one side, the fields in a grid on the other.</summary>
public partial class FormSection
{
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public string? Description { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
