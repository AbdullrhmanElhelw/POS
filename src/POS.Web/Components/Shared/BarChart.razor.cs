using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

/// <summary>A column chart drawn with plain HTML and CSS, so it needs no script and follows the page direction setting.</summary>
public partial class BarChart
{
    private const double MinimumBarPercent = 2;
    private const double MaximumBarPercent = 80;

    [Parameter, EditorRequired]
    public IReadOnlyList<ChartPoint> Points { get; set; } = [];

    [Parameter]
    public string AriaLabel { get; set; } = string.Empty;

    private decimal Maximum => Points.Count == 0 ? 0 : Points.Max(p => p.Value);
    private bool HasNegativeValues => Points.Any(point => point.Value < 0);
    private decimal PositiveMaximum => Math.Max(0, Maximum);
    private decimal NegativeMaximum => Points.Count == 0 ? 0 : Math.Max(0, -Points.Min(point => point.Value));
    private decimal SignedRange => PositiveMaximum + NegativeMaximum;
    private decimal ZeroPercent => SignedRange == 0 ? 0 : NegativeMaximum / SignedRange * 100m;

    private string ZeroStyle => FormattableString.Invariant($"bottom:{ZeroPercent:0.##}%");

    private string SignedBarStyle(ChartPoint point)
    {
        var height = SignedRange == 0 ? 0 : Math.Abs(point.Value) / SignedRange * 100m;
        return point.Value < 0
            ? FormattableString.Invariant($"top:{100m - ZeroPercent:0.##}%;height:{height:0.##}%")
            : FormattableString.Invariant($"bottom:{ZeroPercent:0.##}%;height:{height:0.##}%");
    }

    private static string Format(decimal value) => value switch
    {
        >= 1_000_000m => (value / 1_000_000m).ToString("0.#") + "M",
        >= 1_000m => (value / 1_000m).ToString("0.#") + "K",
        _ => value.ToString("0.##"),
    };

    private string BarClass(ChartPoint point) =>
        "w-full max-w-12 rounded-t-lg transition-all " + (point == Points[^1] ? "bg-brand-500" : "bg-[#9CC7DB] group-hover:bg-brand-500");

    private string BarStyle(ChartPoint point)
    {
        var percent = Maximum <= 0 || point.Value <= 0
            ? MinimumBarPercent
            : Math.Max(MinimumBarPercent, (double)(point.Value / Maximum) * MaximumBarPercent);
        return FormattableString.Invariant($"height:{percent:0.##}%");
    }
}
