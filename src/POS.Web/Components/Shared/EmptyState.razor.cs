using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>What a list shows when there is nothing to list: an icon, a message and optionally the next step.</summary>
public partial class EmptyState
{
    [Parameter]
    public string Icon { get; set; } = "cube";

    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public string? Hint { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
