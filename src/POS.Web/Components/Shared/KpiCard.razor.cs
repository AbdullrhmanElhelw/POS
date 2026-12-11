using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A dashboard figure with a coloured icon badge and a one-line hint.</summary>
public partial class KpiCard
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Value { get; set; } = string.Empty;

    [Parameter]
    public string? Hint { get; set; }

    [Parameter]
    public string Icon { get; set; } = "chart";

    /// <summary>indigo (default), emerald, amber, red or sky.</summary>
    [Parameter]
    public string Tone { get; set; } = "indigo";

    private string IconClass => "flex h-11 w-11 shrink-0 items-center justify-center rounded-full " + (Tone switch
    {
        "emerald" => "bg-emerald-50 text-emerald-600",
        "amber" => "bg-[#F2E8D8] text-brand-900",
        "red" => "bg-[#FBE0D9] text-brand-700",
        "sky" => "bg-[#DFEEF4] text-[#33657B]",
        _ => "bg-[#DFEEF4] text-[#33657B]",
    });
}
