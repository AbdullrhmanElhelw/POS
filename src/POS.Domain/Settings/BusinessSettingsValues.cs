using POS.Domain.Catalog;

namespace POS.Domain.Settings;

public sealed record BusinessSettingsValues(
    string? BusinessName,
    decimal TaxRatePercent,
    string? ReceiptFooter,
    string? CurrencySymbol,
    string? InvoicePrefix,
    decimal MaxDiscountPercent,
    bool AllowNegativeStock,
    string? Phone,
    string? Address,
    string? TaxNumber,
    bool ThermalReceipt,
    string? CurrencyCode = null,
    bool CurrencySymbolBefore = false,
    int CurrencyDecimals = 2,
    WorkMode WorkMode = WorkMode.Shifts,
    PriceTier ActivePriceTier = PriceTier.Tier1,
    bool TaxEnabled = true,
    bool ServiceChargeEnabled = false,
    decimal ServiceChargePercent = 0m);
