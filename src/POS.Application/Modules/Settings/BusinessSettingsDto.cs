namespace POS.Application.Modules.Settings;

public sealed record BusinessSettingsDto(
    string BusinessName,
    decimal TaxRatePercent,
    string? ReceiptFooter,
    string CurrencySymbol = "ج.م",
    string InvoicePrefix = "INV",
    decimal MaxDiscountPercent = 100m,
    bool AllowNegativeStock = false,
    string? Phone = null,
    string? Address = null,
    string? TaxNumber = null,
    bool ThermalReceipt = true,
    string? LogoFileName = null,
    bool BackupAutomatic = true,
    int BackupHour = 2,
    bool ExpensesNeedApproval = false,
    POS.Domain.Settings.PrinterMode PrinterMode = POS.Domain.Settings.PrinterMode.Browser,
    string? PrinterTarget = null,
    int PrinterPaperMm = 80,
    bool PrintAfterSale = false,
    bool KickDrawer = false,
    bool PrinterRaster = true,
    string CurrencyCode = "EGP",
    bool CurrencySymbolBefore = false,
    int CurrencyDecimals = 2,
    POS.Domain.Settings.PrinterMode KitchenPrinterMode = POS.Domain.Settings.PrinterMode.Browser,
    string? KitchenPrinterTarget = null,
    POS.Domain.Settings.WorkMode WorkMode = POS.Domain.Settings.WorkMode.Shifts,
    POS.Domain.Settings.KitchenRoutingLevel KitchenRoutingLevel = POS.Domain.Settings.KitchenRoutingLevel.Category,
    bool PrintBackupReceipt = false,
    POS.Domain.Catalog.PriceTier ActivePriceTier = POS.Domain.Catalog.PriceTier.Tier1,
    POS.Domain.Settings.SystemNodeRole NodeRole = POS.Domain.Settings.SystemNodeRole.Standalone,
    string? HqUrl = null,
    string? BranchCode = null,
    string? BranchSyncKey = null,
    string? BranchDisplayName = null,
    DateTime? LastHqSyncAtUtc = null,
    bool TaxEnabled = true,
    bool ServiceChargeEnabled = false,
    decimal ServiceChargePercent = 0m,
    DateOnly? CurrentBusinessDate = null)
{
    public decimal EffectiveTaxRatePercent => TaxEnabled ? TaxRatePercent : 0m;

    public decimal EffectiveServiceChargePercent => ServiceChargeEnabled ? ServiceChargePercent : 0m;

    public DateOnly EffectiveBusinessDate => CurrentBusinessDate ?? DateOnly.FromDateTime(DateTime.Now);
}
