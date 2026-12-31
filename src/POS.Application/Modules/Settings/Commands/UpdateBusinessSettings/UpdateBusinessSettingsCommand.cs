using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;

public sealed record UpdateBusinessSettingsCommand(
    string BusinessName,
    decimal TaxRatePercent,
    string? ReceiptFooter,
    string? CurrencySymbol = null,
    string? InvoicePrefix = null,
    decimal MaxDiscountPercent = 100m,
    bool AllowNegativeStock = false,
    string? Phone = null,
    string? Address = null,
    string? TaxNumber = null,
    bool ThermalReceipt = true,
    string? CurrencyCode = null,
    bool CurrencySymbolBefore = false,
    int CurrencyDecimals = 2,
    POS.Domain.Settings.WorkMode WorkMode = POS.Domain.Settings.WorkMode.Shifts,
    POS.Domain.Catalog.PriceTier ActivePriceTier = POS.Domain.Catalog.PriceTier.Tier1,
    bool TaxEnabled = true,
    bool ServiceChargeEnabled = false,
    decimal ServiceChargePercent = 0m,
    int DefaultKitchenPrepMinutes = 20,
    string CustomerReceiptLang = "ar",
    string KitchenReceiptLang = "ar",
    bool ChooseOrderTypeFirst = false,
    bool UseSalesByBarcode = true,
    bool RequireVoidReason = true,
    bool RequireReturnReason = false,
    bool PricesIncludeTax = false,
    bool CalcServiceAfterDiscount = true,
    bool CalcTaxAfterDiscount = true,
    bool PrintOrderAfterVoid = false,
    bool PrintSummaryAfterClose = true,
    bool DeliveryMandatoryCollection = false) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SettingsManage;
}
