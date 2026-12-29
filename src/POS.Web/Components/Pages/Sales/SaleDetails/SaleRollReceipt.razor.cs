using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Settings;

namespace POS.Web.Components.Pages.Sales.SaleDetails;

public partial class SaleRollReceipt
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public SaleDto Sale { get; set; } = default!;
    [Parameter] public BusinessSettingsDto? Settings { get; set; }
}
