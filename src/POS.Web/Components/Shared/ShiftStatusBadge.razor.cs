using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Cash;

namespace POS.Web.Components.Shared;

public partial class ShiftStatusBadge
{
    [Parameter, EditorRequired]
    public CashShiftStatus Status { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private string BadgeClass => Status == CashShiftStatus.Open ? "badge badge-green" : "badge badge-gray";
}
