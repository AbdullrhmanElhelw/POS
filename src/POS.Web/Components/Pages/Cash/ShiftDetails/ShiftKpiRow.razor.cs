using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;

namespace POS.Web.Components.Pages.Cash.ShiftDetails;

public partial class ShiftKpiRow
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public CashShiftDto Shift { get; set; } = default!;

    internal static string DifferenceTone(decimal? difference) => difference switch
    {
        null => "text-slate-500",
        < 0 => "text-red-700",
        > 0 => "text-amber-700",
        _ => "text-emerald-700",
    };
}
