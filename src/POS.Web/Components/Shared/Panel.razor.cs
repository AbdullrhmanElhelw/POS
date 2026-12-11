using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A titled white card with an optional "view all" link, used to group dashboard content.</summary>
public partial class Panel
{
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public string? LinkHref { get; set; }

    [Parameter]
    public string? LinkText { get; set; }

    /// <summary>Removes the body padding, for tables and lists that run edge to edge.</summary>
    [Parameter]
    public bool Flush { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
