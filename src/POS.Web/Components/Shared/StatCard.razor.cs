using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A labelled figure with an icon, used on the dashboard and the reports.</summary>
public partial class StatCard
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Value { get; set; } = string.Empty;

    [Parameter]
    public string Icon { get; set; } = "cube";

    /// <summary>"red" for figures that are warnings or costs; anything else uses the brand colour.</summary>
    [Parameter]
    public string? Tone { get; set; }

    private string IconClass => Tone == "red" ? "stat-icon !bg-red-50 !text-red-600" : "stat-icon";
}
