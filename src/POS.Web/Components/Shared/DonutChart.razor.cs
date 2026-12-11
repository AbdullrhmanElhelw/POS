using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A ring chart drawn as stacked SVG arcs (circumference 100, so each value is its percentage).</summary>
public partial class DonutChart
{
    [Parameter, EditorRequired]
    public IReadOnlyList<DonutSlice> Slices { get; set; } = [];

    [Parameter]
    public string CenterLabel { get; set; } = string.Empty;

    [Parameter]
    public string AriaLabel { get; set; } = string.Empty;

    private decimal Total => Slices.Sum(s => s.Value);

    private IEnumerable<(string Color, string Dash, string Offset)> Arcs()
    {
        var total = Total;
        if (total <= 0)
        {
            yield break;
        }

        var consumed = 0d;
        foreach (var slice in Slices.Where(s => s.Value > 0))
        {
            var share = (double)(slice.Value / total) * 100;
            yield return (
                slice.Color,
                string.Create(CultureInfo.InvariantCulture, $"{share:0.##} {100 - share:0.##}"),
                string.Create(CultureInfo.InvariantCulture, $"{-consumed:0.##}"));
            consumed += share;
        }
    }
}
