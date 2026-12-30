using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Printing;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Common;
using POS.Domain.Settings;
using POS.Web.Components.Pages.Settings.Printers;

namespace POS.Web.Components.Pages.Settings;

public partial class PrinterRoutingPage
{
    [Inject] private IKitchenPrinterRoutingService Routing { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private IReadOnlyList<KitchenPrinterDto> _printers = [];
    private IReadOnlyList<KitchenDto> _kitchens = [];
    private IReadOnlyList<LookupItem> _categories = [];
    private readonly List<CategoryRouteRowModel> _routes = [];
    private readonly List<ProductRouteRowModel> _productRoutes = [];
    private IReadOnlyList<string> _errors = [];

    private KitchenRoutingLevel _routingLevel = KitchenRoutingLevel.Category;
    private bool _printBackup;

    private bool _printerModalOpen;
    private int? _editPrinterId;
    private string _pName = string.Empty;
    private PrinterMode _pMode = PrinterMode.Windows;
    private string _pTarget = string.Empty;
    private int _pPaperMm = 80;
    private bool _pIsActive = true;

    private bool _kitchenModalOpen;
    private int? _editKitchenId;
    private string _kName = string.Empty;
    private int? _kPrinterId;
    private bool _kIsActive = true;
    private readonly HashSet<int> _kCategoryIds = [];

    private KitchenPrinterDto? _deleteTarget;
    private KitchenDto? _deleteKitchenTarget;
    private bool _saving;
    private bool _previewOpen;
    private IReadOnlyList<KitchenTicketPreviewDto> _previewTickets = [];

    protected override async Task InitializeAsync()
    {
        var settings = (await Sender.Send(new GetBusinessSettingsQuery())).Value;
        if (settings is not null)
        {
            _routingLevel = settings.KitchenRoutingLevel;
            _printBackup = settings.PrintBackupReceipt;
        }

        var lookups = await Sender.Send(new GetCatalogLookupsQuery());
        _categories = lookups.Value?.Categories ?? [];
        await LoadAllAsync();
    }

    private async Task LoadAllAsync()
    {
        _printers = await Routing.GetPrintersAsync();
        _kitchens = await Routing.GetKitchensAsync();

        var routes = await Routing.GetCategoryRoutesAsync();
        _routes.Clear();
        foreach (var r in routes)
        {
            _routes.Add(new CategoryRouteRowModel
            {
                CategoryId = r.CategoryId,
                KitchenPrinterId = r.KitchenPrinterId,
            });
        }

        var products = await Routing.GetProductRoutesAsync();
        _productRoutes.Clear();
        foreach (var p in products)
        {
            _productRoutes.Add(new ProductRouteRowModel
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryName = p.CategoryName,
                KitchenPrinterId = p.KitchenPrinterId,
            });
        }
    }

    private async Task SaveRoutingSettingsAsync()
    {
        _saving = true;
        try
        {
            await Routing.UpdateRoutingSettingsAsync(_routingLevel, _printBackup);
            Toasts.Success(L["Common.Saved"]);
        }
        finally
        {
            _saving = false;
        }
    }

    private void OpenNewPrinter()
    {
        _editPrinterId = null;
        _pName = string.Empty;
        _pMode = PrinterMode.Windows;
        _pTarget = string.Empty;
        _pPaperMm = 80;
        _pIsActive = true;
        _errors = [];
        _printerModalOpen = true;
    }

    private void OpenEditPrinter(KitchenPrinterDto p)
    {
        _editPrinterId = p.Id;
        _pName = p.Name;
        _pMode = p.Mode;
        _pTarget = p.Target;
        _pPaperMm = p.PaperMm;
        _pIsActive = p.IsActive;
        _errors = [];
        _printerModalOpen = true;
    }

    private async Task SavePrinterAsync()
    {
        _saving = true;
        _errors = [];
        try
        {
            await Routing.SavePrinterAsync(_editPrinterId, _pName, _pMode, _pTarget, _pPaperMm, _pIsActive);
            _printerModalOpen = false;
            Toasts.Success(L["Common.Saved"]);
            await LoadAllAsync();
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _saving = false;
        }
    }

    private void AskDeletePrinter(KitchenPrinterDto p) => _deleteTarget = p;

    private async Task ConfirmDeletePrinterAsync()
    {
        var target = _deleteTarget;
        _deleteTarget = null;
        if (target is null) return;

        await Routing.DeletePrinterAsync(target.Id);
        Toasts.Success(L["Common.Saved"]);
        await LoadAllAsync();
    }

    private void OpenNewKitchen()
    {
        _editKitchenId = null;
        _kName = string.Empty;
        _kPrinterId = _printers.FirstOrDefault()?.Id;
        _kIsActive = true;
        _kCategoryIds.Clear();
        _errors = [];
        _kitchenModalOpen = true;
    }

    private void OpenEditKitchen(KitchenDto k)
    {
        _editKitchenId = k.Id;
        _kName = k.Name;
        _kPrinterId = k.KitchenPrinterId;
        _kIsActive = k.IsActive;
        _kCategoryIds.Clear();
        foreach (var cid in k.CategoryIds) _kCategoryIds.Add(cid);
        _errors = [];
        _kitchenModalOpen = true;
    }

    private async Task SaveKitchenAsync()
    {
        _saving = true;
        _errors = [];
        try
        {
            await Routing.SaveKitchenAsync(_editKitchenId, _kName, _kPrinterId, _kIsActive, _kCategoryIds.ToList());
            _kitchenModalOpen = false;
            Toasts.Success(L["Common.Saved"]);
            await LoadAllAsync();
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _saving = false;
        }
    }

    private void AskDeleteKitchen(KitchenDto k) => _deleteKitchenTarget = k;

    private async Task ConfirmDeleteKitchenAsync()
    {
        var target = _deleteKitchenTarget;
        _deleteKitchenTarget = null;
        if (target is null) return;

        await Routing.DeleteKitchenAsync(target.Id);
        Toasts.Success(L["Common.Saved"]);
        await LoadAllAsync();
    }

    private async Task SaveRoutesAsync()
    {
        _saving = true;
        _errors = [];
        try
        {
            var inputs = _routes
                .Where(r => r.CategoryId > 0 && r.KitchenPrinterId > 0)
                .Select(r => new CategoryPrinterRouteInput(r.CategoryId, r.KitchenPrinterId))
                .ToList();
            await Routing.SaveCategoryRoutesAsync(inputs);
            Toasts.Success(L["Common.Saved"]);
            await LoadAllAsync();
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task SaveProductRoutesAsync()
    {
        _saving = true;
        _errors = [];
        try
        {
            var inputs = _productRoutes
                .Select(p => new ProductPrinterRouteInput(p.ProductId, p.KitchenPrinterId))
                .ToList();
            await Routing.SaveProductRoutesAsync(inputs);
            Toasts.Success(L["Common.Saved"]);
            await LoadAllAsync();
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task OpenPreviewAsync()
    {
        var arabic = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        _previewTickets = await Routing.PreviewSampleTicketsAsync(_routingLevel, _printBackup, arabic);
        _previewOpen = true;
    }
}
