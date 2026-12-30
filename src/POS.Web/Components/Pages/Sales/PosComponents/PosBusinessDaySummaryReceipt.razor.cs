using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosBusinessDaySummaryReceipt
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public ShiftReportDto? Report { get; set; }
    [Parameter] public string BusinessName { get; set; } = string.Empty;
    [Parameter] public DateOnly ClosedDate { get; set; }
    [Parameter] public DateOnly NextDate { get; set; }
}
