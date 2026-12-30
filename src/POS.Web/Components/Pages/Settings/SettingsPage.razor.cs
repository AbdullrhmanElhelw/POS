using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Printing.Commands;
using POS.Application.Modules.Settings.Commands.SetBusinessLogo;
using POS.Application.Modules.Settings.Commands.UpdatePrinter;
using POS.Domain.Settings;
using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;

namespace POS.Web.Components.Pages.Settings;

public partial class SettingsPage
{
    private IReadOnlyList<string> _errors = [];
    private string _name = string.Empty;
    private decimal _tax;
    private bool _taxEnabled = true;
    private bool _serviceChargeEnabled;
    private decimal _serviceChargePercent;
    private string? _footer;
    private string? _currency;
    private string _currencyCode = "EGP";
    private bool _symbolBefore;
    private int _decimals = 2;
    private string? _logoPreview;

    private void OnPositionChanged(ChangeEventArgs e) => _symbolBefore = e.Value?.ToString() == "before";

    private string PreviewMoney => new POS.Application.Modules.Settings.CurrencyFormat(
        string.IsNullOrWhiteSpace(_currency) ? _currencyCode : _currency, _currencyCode, _symbolBefore, Math.Clamp(_decimals, 0, 3)).Format(1234567.5m);
    private string? _prefix;
    private decimal _maxDiscount = 100m;
    private bool _allowNegative;
    private string? _phone;
    private string? _address;
    private string? _taxNumber;
    private bool _thermal = true;

    private void OnFormatChanged(ChangeEventArgs e) => _thermal = e.Value?.ToString() == "thermal";
    private bool _expenseApproval;
    private WorkMode _workMode = WorkMode.Shifts;
    private POS.Domain.Catalog.PriceTier _activePriceTier = POS.Domain.Catalog.PriceTier.Tier1;
    private PrinterMode _printerMode = PrinterMode.Browser;
    private string? _printerTarget;
    private int _paperMm = 80;
    private bool _printAfterSale;
    private bool _kickDrawer;
    private bool _printerRaster = true;
    private PrinterMode _kitchenPrinterMode = PrinterMode.Browser;
    private string? _kitchenPrinterTarget;
    private bool _testing;
    private string? _testResult;
    private bool _testOk;
    private bool _saving;
    private bool _saved;
    private string? _logo;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override async Task InitializeAsync()
    {
        var settings = (await Sender.Send(new GetBusinessSettingsQuery())).Value;
        if (settings is not null)
        {
            _name = settings.BusinessName;
            _tax = settings.TaxRatePercent;
            _taxEnabled = settings.TaxEnabled;
            _serviceChargeEnabled = settings.ServiceChargeEnabled;
            _serviceChargePercent = settings.ServiceChargePercent;
            _footer = settings.ReceiptFooter;
            _currency = settings.CurrencySymbol;
            _currencyCode = settings.CurrencyCode;
            _symbolBefore = settings.CurrencySymbolBefore;
            _decimals = settings.CurrencyDecimals;
            _prefix = settings.InvoicePrefix;
            _maxDiscount = settings.MaxDiscountPercent;
            _allowNegative = settings.AllowNegativeStock;
            _phone = settings.Phone;
            _address = settings.Address;
            _taxNumber = settings.TaxNumber;
            _thermal = settings.ThermalReceipt;
            _expenseApproval = settings.ExpensesNeedApproval;
            _workMode = settings.WorkMode;
            _activePriceTier = settings.ActivePriceTier;
            _printerMode = settings.PrinterMode;
            _printerTarget = settings.PrinterTarget;
            _paperMm = settings.PrinterPaperMm;
            _printAfterSale = settings.PrintAfterSale;
            _kickDrawer = settings.KickDrawer;
            _printerRaster = settings.PrinterRaster;
            _kitchenPrinterMode = settings.KitchenPrinterMode;
            _kitchenPrinterTarget = settings.KitchenPrinterTarget;
            _logo = settings.LogoFileName;
        }
    }

    private async Task UploadLogoAsync(InputFileChangeEventArgs args)
    {
        using var buffer = new MemoryStream();
        try
        {
            await using var stream = args.File.OpenReadStream(POS.Application.Modules.Catalog.Products.Commands.SetProductImage.SetProductImageCommandHandler.MaxBytes + 1);
            await stream.CopyToAsync(buffer);
        }
        catch (IOException)
        {
            _errors = [POS.Domain.Catalog.CatalogErrors.ImageTooLarge];
            return;
        }

        _logoPreview = $"data:{args.File.ContentType};base64,{Convert.ToBase64String(buffer.ToArray())}";
        var result = await Sender.Send(new SetBusinessLogoCommand(buffer.ToArray(), args.File.ContentType));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            await InitializeAsync();
            Toasts.Success(L["Settings.Saved"]);
        }
    }

    private async Task RemoveLogoAsync()
    {
        var result = await Sender.Send(new SetBusinessLogoCommand(null, null));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            _logo = null;
            _logoPreview = null;
        }
    }

    private async Task SaveAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new UpdateBusinessSettingsCommand(
                _name, _tax, _footer, _currency, _prefix, _maxDiscount, _allowNegative, _phone, _address, _taxNumber, _thermal,
                _currencyCode, _symbolBefore, _decimals, _workMode, _activePriceTier,
                _taxEnabled, _serviceChargeEnabled, _serviceChargePercent));
            if (result.IsSuccess)
            {
                result = await Sender.Send(new POS.Application.Modules.Settings.Commands.UpdateExpenseApproval.UpdateExpenseApprovalCommand(_expenseApproval));
            }

            if (result.IsSuccess)
            {
                result = await SavePrinterAsync();
            }

            _errors = result.Errors;
            _saved = result.IsSuccess;
            if (_saved)
            {
                Toasts.Success(L["Settings.Saved"]);
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private Task<POS.Application.Common.Results.Result> SavePrinterAsync() =>
        Sender.Send(new UpdatePrinterCommand(_printerMode, _printerTarget, _paperMm, _printAfterSale, _kickDrawer, _printerRaster, _kitchenPrinterMode, _kitchenPrinterTarget));

    private string TargetHint => _printerMode switch
    {
        PrinterMode.Windows => L["Printer.Hint.Windows"],
        PrinterMode.Network => L["Printer.Hint.Network"],
        PrinterMode.Serial => L["Printer.Hint.Serial"],
        _ => string.Empty,
    };

    private async Task TestPrintAsync()
    {
        if (_testing)
        {
            return;
        }

        _testing = true;
        _testResult = null;
        try
        {
            var saved = await SavePrinterAsync();
            var result = saved.IsSuccess
                ? await Sender.Send(new TestPrintCommand(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar"))
                : saved;
            _testOk = result.IsSuccess;
            _testResult = result.IsSuccess ? L["Printer.TestOk"].Value : string.Join(" ", result.Errors.Select(e => L[e].Value));
            if (_testOk)
            {
                Toasts.Success(_testResult);
            }
            else
            {
                Toasts.Error(_testResult);
            }
        }
        finally
        {
            _testing = false;
        }
    }
}
