using Microsoft.Extensions.Caching.Memory;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Sales;
using POS.Domain.Settings;

namespace POS.Application.Modules.Settings;

/// <summary>Reads the business settings through a short cache, because every sale and every page header needs them.</summary>
public sealed class BusinessSettingsProvider(IBusinessSettingsRepository repository, IMemoryCache cache) : ISalesSettings, IInventorySettings
{
    private const string CacheKey = "business-settings";

    public async Task<BusinessSettingsDto> GetAsync(CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(CacheKey, out BusinessSettingsDto? cached) && cached is not null)
        {
            return cached;
        }

        var s = await repository.FindAsync(cancellationToken) ?? BusinessSettings.CreateDefault();
        var dto = new BusinessSettingsDto(
            s.BusinessName, s.TaxRatePercent, s.ReceiptFooter, s.CurrencySymbol, s.InvoicePrefix, s.MaxDiscountPercent,
            s.AllowNegativeStock, s.Phone, s.Address, s.TaxNumber, s.ThermalReceipt, s.LogoFileName, s.BackupAutomatic, s.BackupHour, s.ExpensesNeedApproval,
            s.PrinterMode, s.PrinterTarget, s.PrinterPaperMm, s.PrintAfterSale, s.KickDrawer, s.PrinterRaster,
            s.CurrencyCode, s.CurrencySymbolBefore, s.CurrencyDecimals,
            s.KitchenPrinterMode, s.KitchenPrinterTarget, s.WorkMode, s.KitchenRoutingLevel, s.PrintBackupReceipt,
            s.ActivePriceTier, s.NodeRole, s.HqUrl, s.BranchCode, s.BranchSyncKey, s.BranchDisplayName, s.LastHqSyncAtUtc,
            s.TaxEnabled, s.ServiceChargeEnabled, s.ServiceChargePercent, s.CurrentBusinessDate,
            s.DefaultKitchenPrepMinutes, s.CustomerReceiptLang, s.KitchenReceiptLang,
            s.ChooseOrderTypeFirst, s.UseSalesByBarcode, s.RequireVoidReason, s.RequireReturnReason,
            s.PricesIncludeTax, s.CalcServiceAfterDiscount, s.CalcTaxAfterDiscount,
            s.PrintOrderAfterVoid, s.PrintSummaryAfterClose, s.DeliveryMandatoryCollection);
        cache.Set(CacheKey, dto, TimeSpan.FromMinutes(10));
        return dto;
    }

    public async Task<decimal> GetTaxRatePercentAsync(CancellationToken cancellationToken) => (await GetAsync(cancellationToken)).EffectiveTaxRatePercent;

    public async Task<bool> AllowNegativeStockAsync(CancellationToken cancellationToken) => (await GetAsync(cancellationToken)).AllowNegativeStock;

    public void Invalidate() => cache.Remove(CacheKey);
}
