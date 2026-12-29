using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash;

namespace POS.Web.Components.Pages.Cash.ShiftDetails;

public partial class ShiftMovementsTable
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<CashMovementDto> Movements { get; set; } = [];
}
