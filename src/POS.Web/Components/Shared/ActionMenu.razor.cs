using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A "More" dropdown for the secondary actions of a page, so the header keeps one main button.</summary>
public partial class ActionMenu
{
    [Parameter, EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
