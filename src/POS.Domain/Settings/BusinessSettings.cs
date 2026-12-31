using POS.Domain.Branches;
using POS.Domain.Catalog;
using POS.Domain.Common;

namespace POS.Domain.Settings;

/// <summary>The single row of business-wide settings: what the invoice header says, the tax rate and the receipt footer.</summary>
public sealed class BusinessSettings : Entity
{
    public const int NameMaxLength = 100;
    public const int FooterMaxLength = 200;
    public const decimal MaxTaxRate = 100m;
    public const int CurrencyMaxLength = 10;
    public const int PrefixMaxLength = 10;
    public const int ContactMaxLength = 200;
    public const string DefaultCurrencySymbol = "ج.م";
    public const string DefaultInvoicePrefix = "INV";
    public const string DefaultCurrencyCode = "EGP";
    public const int CurrencyCodeLength = 3;
    public const int MaxCurrencyDecimals = 3;

    private BusinessSettings()
    {
    }

    public string BusinessName { get; private set; } = string.Empty;

    /// <summary>Tax added to every sale, as a percent of the amount after discounts. Zero means no tax.</summary>
    public decimal TaxRatePercent { get; private set; }

    /// <summary>Master switch for sales tax; when false, no tax is applied even if a tax rate is configured.</summary>
    public bool TaxEnabled { get; private set; } = true;

    /// <summary>Master switch for Dine-In service charge.</summary>
    public bool ServiceChargeEnabled { get; private set; }

    /// <summary>Dine-In service charge percent applied to the net subtotal after discounts.</summary>
    public decimal ServiceChargePercent { get; private set; }

    public int DefaultKitchenPrepMinutes { get; private set; } = 20;

    public string CustomerReceiptLang { get; private set; } = "ar";

    public string KitchenReceiptLang { get; private set; } = "ar";

    public bool ChooseOrderTypeFirst { get; private set; }

    public bool UseSalesByBarcode { get; private set; } = true;

    public bool RequireVoidReason { get; private set; } = true;

    public bool RequireReturnReason { get; private set; }

    public bool PricesIncludeTax { get; private set; }

    public bool CalcServiceAfterDiscount { get; private set; } = true;

    public bool CalcTaxAfterDiscount { get; private set; } = true;

    public bool PrintOrderAfterVoid { get; private set; }

    public bool PrintSummaryAfterClose { get; private set; } = true;

    public bool DeliveryMandatoryCollection { get; private set; }

    public decimal EffectiveTaxRatePercent => TaxEnabled ? TaxRatePercent : 0m;

    public decimal EffectiveServiceChargePercent => ServiceChargeEnabled ? ServiceChargePercent : 0m;

    /// <summary>Active business day in DailyClose mode; advances to the next day upon closing the business day.</summary>
    public DateOnly? CurrentBusinessDate { get; private set; }

    public DateOnly GetEffectiveBusinessDate(DateOnly today) => CurrentBusinessDate ?? today;

    public void SetBusinessDate(DateOnly date)
    {
        CurrentBusinessDate = date;
        MarkUpdated();
    }

    public string? ReceiptFooter { get; private set; }

    /// <summary>Shown next to amounts on the receipt and the sales screen.</summary>
    public string CurrencySymbol { get; private set; } = DefaultCurrencySymbol;

    /// <summary>ISO 4217 code of the business currency, for example EGP or USD.</summary>
    public string CurrencyCode { get; private set; } = DefaultCurrencyCode;

    /// <summary>True puts the symbol before the amount ($ 10.00); false puts it after (10.00 ج.م).</summary>
    public bool CurrencySymbolBefore { get; private set; }

    /// <summary>How many decimal places every amount shows, 0 to 3.</summary>
    public int CurrencyDecimals { get; private set; } = 2;

    /// <summary>Starts every invoice number, for example INV gives INV-241204-AB12CD.</summary>
    public string InvoicePrefix { get; private set; } = DefaultInvoicePrefix;

    /// <summary>The most a cashier may take off one invoice (line and invoice discounts together), as a percent of the subtotal.</summary>
    public decimal MaxDiscountPercent { get; private set; } = 100m;

    /// <summary>When false, no sale or movement may take a stock balance below zero.</summary>
    public bool AllowNegativeStock { get; private set; }

    public string? Phone { get; private set; }

    public string? Address { get; private set; }

    public string? TaxNumber { get; private set; }

    /// <summary>True prints receipts for an 80 mm thermal roll; false prints on A4.</summary>
    public bool ThermalReceipt { get; private set; } = true;

    /// <summary>Stored logo file name, or null when there is no logo.</summary>
    public string? LogoFileName { get; private set; }

    /// <summary>Whether the nightly backup runs.</summary>
    public bool BackupAutomatic { get; private set; } = true;

    /// <summary>Local hour of day (0-23) of the automatic backup.</summary>
    public int BackupHour { get; private set; } = 2;

    public bool ExpensesNeedApproval { get; private set; }

    public PrinterMode PrinterMode { get; private set; } = PrinterMode.Browser;

    /// <summary>Windows printer name, host:port for a network printer, or a serial port such as COM3.</summary>
    public string? PrinterTarget { get; private set; }

    /// <summary>Paper roll width in millimetres: 58 or 80.</summary>
    public int PrinterPaperMm { get; private set; } = 80;

    /// <summary>Print the receipt automatically after each sale.</summary>
    public bool PrintAfterSale { get; private set; }

    public bool KickDrawer { get; private set; }

    /// <summary>Send the receipt as a picture so Arabic always prints correctly. Off sends plain Latin text.</summary>
    public bool PrinterRaster { get; private set; } = true;

    public PrinterMode KitchenPrinterMode { get; private set; } = PrinterMode.Browser;

    public WorkMode WorkMode { get; private set; } = WorkMode.Shifts;

    public KitchenRoutingLevel KitchenRoutingLevel { get; private set; } = KitchenRoutingLevel.Category;

    public bool PrintBackupReceipt { get; private set; }

    public PriceTier ActivePriceTier { get; private set; } = PriceTier.Tier1;

    public SystemNodeRole NodeRole { get; private set; } = SystemNodeRole.Standalone;

    public const int HqUrlMaxLength = 300;

    public string? HqUrl { get; private set; }

    public string? BranchCode { get; private set; }

    public string? BranchSyncKey { get; private set; }

    public string? BranchDisplayName { get; private set; }

    public DateTime? LastHqSyncAtUtc { get; private set; }

    public void SetActivePriceTier(PriceTier tier)
    {
        if (!Enum.IsDefined(tier))
        {
            throw new DomainException(BranchErrors.PriceTierInvalid);
        }

        ActivePriceTier = tier;
        MarkUpdated();
    }

    public void UpdateHqSyncConfig(SystemNodeRole role, string? hqUrl, string? branchCode, string? branchSyncKey)
    {
        NodeRole = role;
        if (role == SystemNodeRole.Branch)
        {
            HqUrl = Text.Optional(hqUrl, HqUrlMaxLength, SettingsErrors.ContactTooLong)?.TrimEnd('/');
            BranchCode = Text.Optional(branchCode, Branch.CodeMaxLength, BranchErrors.CodeTooLong)?.ToUpperInvariant();
            BranchSyncKey = Text.Optional(branchSyncKey, Branch.SyncKeyMaxLength, BranchErrors.SyncKeyRequired);
        }
        else
        {
            HqUrl = Text.Optional(hqUrl, HqUrlMaxLength, SettingsErrors.ContactTooLong)?.TrimEnd('/');
            BranchCode = null;
            BranchSyncKey = null;
        }

        MarkUpdated();
    }

    public void RecordHqSync(string branchName, PriceTier tier, DateTime syncedAtUtc)
    {
        BranchDisplayName = Text.Optional(branchName, Branch.NameMaxLength, BranchErrors.NameTooLong);
        if (Enum.IsDefined(tier))
        {
            ActivePriceTier = tier;
        }

        LastHqSyncAtUtc = syncedAtUtc;
        MarkUpdated();
    }

    public void UpdateKitchenRouting(KitchenRoutingLevel level, bool printBackupReceipt)
    {
        KitchenRoutingLevel = level;
        PrintBackupReceipt = printBackupReceipt;
        MarkUpdated();
    }

    /// <summary>Second printer (Kitchen) target: Windows printer name, host:port, or serial port.</summary>
    public string? KitchenPrinterTarget { get; private set; }

    public const int PrinterTargetMaxLength = 120;

    public void SetKitchenPrinter(PrinterMode mode, string? target)
    {
        KitchenPrinterMode = mode;
        KitchenPrinterTarget = mode == PrinterMode.Browser
            ? null
            : Text.Optional(target, PrinterTargetMaxLength, SettingsErrors.ContactTooLong);
        MarkUpdated();
    }

    public void SetPrinter(PrinterMode mode, string? target, int paperMm, bool printAfterSale, bool kickDrawer, bool raster)
    {
        if (paperMm is not (58 or 80))
        {
            throw new DomainException(SettingsErrors.PrinterPaperInvalid);
        }

        var cleaned = Text.Optional(target, PrinterTargetMaxLength, SettingsErrors.PrinterTargetInvalid);
        if (mode != PrinterMode.Browser && cleaned is null)
        {
            throw new DomainException(SettingsErrors.PrinterTargetRequired);
        }

        if (mode == PrinterMode.Network && !PrinterAddress.TryParse(cleaned!, out _, out _))
        {
            throw new DomainException(SettingsErrors.PrinterTargetInvalid);
        }

        PrinterMode = mode;
        PrinterTarget = mode == PrinterMode.Browser ? null : cleaned;
        PrinterPaperMm = paperMm;
        PrintAfterSale = mode != PrinterMode.Browser && printAfterSale;
        KickDrawer = mode != PrinterMode.Browser && kickDrawer;
        PrinterRaster = raster;
        MarkUpdated();
    }

    public void SetExpenseApproval(bool required)
    {
        ExpensesNeedApproval = required;
    }

    public void SetBackupSchedule(bool enabled, int hour)
    {
        if (hour is < 0 or > 23)
        {
            throw new DomainException(SettingsErrors.BackupHourInvalid);
        }

        BackupAutomatic = enabled;
        BackupHour = hour;
    }

    public void SetLogo(string? fileName)
    {
        LogoFileName = fileName;
    }

    public static BusinessSettings CreateDefault() => new() { BusinessName = "نقطة البيع" };

    public void Update(BusinessSettingsValues values)
    {
        if (values.TaxRatePercent is < 0 or > MaxTaxRate)
        {
            throw new DomainException(SettingsErrors.TaxRateInvalid);
        }

        if (values.ServiceChargePercent is < 0 or > MaxTaxRate)
        {
            throw new DomainException(SettingsErrors.ServiceChargeInvalid);
        }

        if (values.MaxDiscountPercent is < 0 or > 100)
        {
            throw new DomainException(SettingsErrors.DiscountLimitInvalid);
        }

        var prefix = (values.InvoicePrefix ?? string.Empty).Trim().ToUpperInvariant();
        if (prefix.Length == 0)
        {
            prefix = DefaultInvoicePrefix;
        }

        if (prefix.Length > PrefixMaxLength || !prefix.All(c => char.IsAsciiLetterOrDigit(c)))
        {
            throw new DomainException(SettingsErrors.PrefixInvalid);
        }

        var code = (values.CurrencyCode ?? DefaultCurrencyCode).Trim().ToUpperInvariant();
        if (code.Length != CurrencyCodeLength || !code.All(char.IsAsciiLetter))
        {
            throw new DomainException(SettingsErrors.CurrencyCodeInvalid);
        }

        if (values.CurrencyDecimals is < 0 or > MaxCurrencyDecimals)
        {
            throw new DomainException(SettingsErrors.CurrencyDecimalsInvalid);
        }

        BusinessName = Text.Required(values.BusinessName, NameMaxLength, SettingsErrors.BusinessNameRequired, SettingsErrors.BusinessNameTooLong);
        TaxRatePercent = values.TaxRatePercent;
        TaxEnabled = values.TaxEnabled;
        ServiceChargeEnabled = values.ServiceChargeEnabled;
        ServiceChargePercent = values.ServiceChargePercent;
        ReceiptFooter = Text.Optional(values.ReceiptFooter, FooterMaxLength, SettingsErrors.FooterTooLong);
        CurrencySymbol = Text.Optional(values.CurrencySymbol, CurrencyMaxLength, SettingsErrors.CurrencyTooLong) ?? DefaultCurrencySymbol;
        CurrencyCode = code;
        CurrencySymbolBefore = values.CurrencySymbolBefore;
        CurrencyDecimals = values.CurrencyDecimals;
        InvoicePrefix = prefix;
        MaxDiscountPercent = values.MaxDiscountPercent;
        AllowNegativeStock = values.AllowNegativeStock;
        Phone = Text.Optional(values.Phone, ContactMaxLength, SettingsErrors.ContactTooLong);
        Address = Text.Optional(values.Address, ContactMaxLength, SettingsErrors.ContactTooLong);
        TaxNumber = Text.Optional(values.TaxNumber, ContactMaxLength, SettingsErrors.ContactTooLong);
        ThermalReceipt = values.ThermalReceipt;
        WorkMode = values.WorkMode;
        if (Enum.IsDefined(values.ActivePriceTier))
        {
            ActivePriceTier = values.ActivePriceTier;
        }

        DefaultKitchenPrepMinutes = Math.Clamp(values.DefaultKitchenPrepMinutes, 1, 240);
        CustomerReceiptLang = values.CustomerReceiptLang == "en" ? "en" : "ar";
        KitchenReceiptLang = values.KitchenReceiptLang == "en" ? "en" : "ar";
        ChooseOrderTypeFirst = values.ChooseOrderTypeFirst;
        UseSalesByBarcode = values.UseSalesByBarcode;
        RequireVoidReason = values.RequireVoidReason;
        RequireReturnReason = values.RequireReturnReason;
        PricesIncludeTax = values.PricesIncludeTax;
        CalcServiceAfterDiscount = values.CalcServiceAfterDiscount;
        CalcTaxAfterDiscount = values.CalcTaxAfterDiscount;
        PrintOrderAfterVoid = values.PrintOrderAfterVoid;
        PrintSummaryAfterClose = values.PrintSummaryAfterClose;
        DeliveryMandatoryCollection = values.DeliveryMandatoryCollection;

        MarkUpdated();
    }
}
