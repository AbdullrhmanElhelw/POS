using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Cash.ShiftDetails;

public partial class ShiftOpenActions
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public CashShiftDto Shift { get; set; } = default!;
    [Parameter, EditorRequired] public CashMovementFormModel Movement { get; set; } = default!;
    [Parameter, EditorRequired] public CloseShiftFormModel CloseModel { get; set; } = default!;
    [Parameter] public bool Busy { get; set; }
    [Parameter] public bool IsDailyMode { get; set; }
    [Parameter] public EventCallback OnRecordMovement { get; set; }
    [Parameter] public EventCallback OnCloseShift { get; set; }
}
