using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;

namespace POS.Web.Components.Pages.Cash.ShiftDetails;

public partial class ShiftHeaderCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public CashShiftDto Shift { get; set; } = default!;
    [Parameter] public int ShiftId { get; set; }
    [Parameter] public bool IsDailyMode { get; set; }
}
