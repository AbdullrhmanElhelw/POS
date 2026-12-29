using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Inventory.Components;

public partial class StockCountKpiBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public int CountedLines { get; set; }
    [Parameter] public int TotalLines { get; set; }
    [Parameter] public decimal Surplus { get; set; }
    [Parameter] public decimal Shortage { get; set; }
}
