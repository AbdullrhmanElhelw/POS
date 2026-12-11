using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

public partial class FormField
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>The id of the input element this label describes.</summary>
    [Parameter, EditorRequired]
    public string For { get; set; } = string.Empty;

    /// <summary>Short help shown under the input.</summary>
    [Parameter]
    public string? Hint { get; set; }

    /// <summary>Adds the red asterisk next to the label.</summary>
    [Parameter]
    public bool Required { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
