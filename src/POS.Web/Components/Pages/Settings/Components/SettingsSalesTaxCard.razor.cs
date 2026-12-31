using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Settings.Components;

public partial class SettingsSalesTaxCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool PricesIncludeTax { get; set; }
    [Parameter] public EventCallback<bool> PricesIncludeTaxChanged { get; set; }

    [Parameter] public bool CalcTaxAfterDiscount { get; set; }
    [Parameter] public EventCallback<bool> CalcTaxAfterDiscountChanged { get; set; }

    [Parameter] public bool CalcServiceAfterDiscount { get; set; }
    [Parameter] public EventCallback<bool> CalcServiceAfterDiscountChanged { get; set; }

    [Parameter] public bool ChooseOrderTypeFirst { get; set; }
    [Parameter] public EventCallback<bool> ChooseOrderTypeFirstChanged { get; set; }

    [Parameter] public bool UseSalesByBarcode { get; set; }
    [Parameter] public EventCallback<bool> UseSalesByBarcodeChanged { get; set; }

    [Parameter] public bool RequireVoidReason { get; set; }
    [Parameter] public EventCallback<bool> RequireVoidReasonChanged { get; set; }

    [Parameter] public bool RequireReturnReason { get; set; }
    [Parameter] public EventCallback<bool> RequireReturnReasonChanged { get; set; }
}
