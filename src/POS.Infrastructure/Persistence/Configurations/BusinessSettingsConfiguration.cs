using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Settings;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class BusinessSettingsConfiguration : IEntityTypeConfiguration<BusinessSettings>
{
    public void Configure(EntityTypeBuilder<BusinessSettings> builder)
    {
        builder.ToTable("BusinessSettings");
        builder.Property(s => s.BusinessName).HasMaxLength(BusinessSettings.NameMaxLength).IsRequired();
        builder.Property(s => s.TaxRatePercent).HasPrecision(9, 4);
        builder.Property(s => s.TaxEnabled).HasDefaultValue(true);
        builder.Property(s => s.ServiceChargeEnabled).HasDefaultValue(false);
        builder.Property(s => s.ServiceChargePercent).HasPrecision(9, 4).HasDefaultValue(0m);
        builder.Property(s => s.CurrentBusinessDate);
        builder.Ignore(s => s.EffectiveTaxRatePercent);
        builder.Ignore(s => s.EffectiveServiceChargePercent);
        builder.Property(s => s.ReceiptFooter).HasMaxLength(BusinessSettings.FooterMaxLength);
        builder.Property(s => s.CurrencySymbol).HasMaxLength(BusinessSettings.CurrencyMaxLength).IsRequired().HasDefaultValue(BusinessSettings.DefaultCurrencySymbol);
        builder.Property(s => s.CurrencyCode).HasMaxLength(BusinessSettings.CurrencyCodeLength).IsRequired().HasDefaultValue(BusinessSettings.DefaultCurrencyCode);
        builder.Property(s => s.CurrencySymbolBefore).HasDefaultValue(false);
        builder.Property(s => s.CurrencyDecimals).HasDefaultValue(2);
        builder.Property(s => s.InvoicePrefix).HasMaxLength(BusinessSettings.PrefixMaxLength).IsRequired().HasDefaultValue(BusinessSettings.DefaultInvoicePrefix);
        builder.Property(s => s.MaxDiscountPercent).HasPrecision(5, 2).HasDefaultValue(100m);
        builder.Property(s => s.AllowNegativeStock).HasDefaultValue(false);
        builder.Property(s => s.Phone).HasMaxLength(BusinessSettings.ContactMaxLength);
        builder.Property(s => s.Address).HasMaxLength(BusinessSettings.ContactMaxLength);
        builder.Property(s => s.TaxNumber).HasMaxLength(BusinessSettings.ContactMaxLength);
        builder.Property(s => s.ThermalReceipt).HasDefaultValue(true);
        builder.Property(s => s.PrinterTarget).HasMaxLength(BusinessSettings.PrinterTargetMaxLength);
        builder.Property(s => s.KitchenPrinterTarget).HasMaxLength(BusinessSettings.PrinterTargetMaxLength);
        builder.Property(s => s.PrinterPaperMm).HasDefaultValue(80);
        builder.Property(s => s.PrinterRaster).HasDefaultValue(true);
        builder.Property(s => s.ActivePriceTier).HasDefaultValue(POS.Domain.Catalog.PriceTier.Tier1);
        builder.Property(s => s.NodeRole).HasDefaultValue(SystemNodeRole.Standalone);
        builder.Property(s => s.HqUrl).HasMaxLength(BusinessSettings.HqUrlMaxLength);
        builder.Property(s => s.BranchCode).HasMaxLength(POS.Domain.Branches.Branch.CodeMaxLength);
        builder.Property(s => s.BranchSyncKey).HasMaxLength(POS.Domain.Branches.Branch.SyncKeyMaxLength);
        builder.Property(s => s.BranchDisplayName).HasMaxLength(POS.Domain.Branches.Branch.NameMaxLength);
        builder.Property(s => s.DefaultKitchenPrepMinutes).HasDefaultValue(20);
        builder.Property(s => s.CustomerReceiptLang).HasMaxLength(5).IsRequired().HasDefaultValue("ar");
        builder.Property(s => s.KitchenReceiptLang).HasMaxLength(5).IsRequired().HasDefaultValue("ar");
        builder.Property(s => s.UseSalesByBarcode).HasDefaultValue(true);
        builder.Property(s => s.RequireVoidReason).HasDefaultValue(true);
        builder.Property(s => s.RequireReturnReason).HasDefaultValue(false);
        builder.Property(s => s.CalcServiceAfterDiscount).HasDefaultValue(true);
        builder.Property(s => s.CalcTaxAfterDiscount).HasDefaultValue(true);
        builder.Property(s => s.PrintSummaryAfterClose).HasDefaultValue(true);
    }
}
