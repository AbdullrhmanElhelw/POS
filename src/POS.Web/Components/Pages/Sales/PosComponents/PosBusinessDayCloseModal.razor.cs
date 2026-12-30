using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosBusinessDayCloseModal
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool Open { get; set; }
    [Parameter] public DateOnly BusinessDate { get; set; }
    [Parameter] public decimal ExpectedAmount { get; set; }
    [Parameter] public decimal CountedAmount { get; set; }
    [Parameter] public EventCallback<decimal> CountedAmountChanged { get; set; }
    [Parameter] public bool Busy { get; set; }
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
    [Parameter] public EventCallback OnConfirm { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private string DifferenceTone => (CountedAmount - ExpectedAmount) switch
    {
        < 0 => "text-red-700",
        > 0 => "text-amber-700",
        _ => "text-emerald-700",
    };

    private Task OnCountedInput(ChangeEventArgs e)
    {
        var value = decimal.TryParse(e.Value?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
            ? Math.Max(0, parsed)
            : 0m;
        return CountedAmountChanged.InvokeAsync(value);
    }
}
