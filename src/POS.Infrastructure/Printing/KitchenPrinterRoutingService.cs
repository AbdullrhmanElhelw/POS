using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Printing;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Settings;
using POS.Domain.Common;
using POS.Domain.Sales;
using POS.Domain.Settings;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Printing;

public sealed class KitchenPrinterRoutingService(PosDbContext db, BusinessSettingsProvider settingsProvider) : IKitchenPrinterRoutingService
{
    public async Task<IReadOnlyList<KitchenPrinterDto>> GetPrintersAsync(CancellationToken ct = default) =>
        await db.KitchenPrinters.AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new KitchenPrinterDto(p.Id, p.Name, p.Mode, p.Target, p.PaperMm, p.IsActive))
            .ToListAsync(ct);

    public async Task SavePrinterAsync(int? id, string name, PrinterMode mode, string target, int paperMm, bool isActive, CancellationToken ct = default)
    {
        if (id is { } pid)
        {
            var existing = await db.KitchenPrinters.FirstOrDefaultAsync(p => p.Id == pid, ct)
                ?? throw new DomainException("Printer.NotFound");
            existing.Update(name, mode, target, paperMm, isActive);
        }
        else
        {
            db.KitchenPrinters.Add(KitchenPrinter.Create(name, mode, target, paperMm, isActive));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task DeletePrinterAsync(int id, CancellationToken ct = default)
    {
        var routes = await db.CategoryPrinterRoutes.Where(r => r.KitchenPrinterId == id).ToListAsync(ct);
        if (routes.Count > 0) db.CategoryPrinterRoutes.RemoveRange(routes);

        var products = await db.Products.Where(p => p.KitchenPrinterId == id).ToListAsync(ct);
        foreach (var product in products) product.SetKitchenPrinter(null);

        var kitchens = await db.Kitchens.Where(k => k.KitchenPrinterId == id).ToListAsync(ct);
        foreach (var k in kitchens) k.Update(k.Name, null, k.IsActive);

        var printer = await db.KitchenPrinters.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (printer is not null) db.KitchenPrinters.Remove(printer);

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<KitchenDto>> GetKitchensAsync(CancellationToken ct = default)
    {
        var kitchens = await db.Kitchens.AsNoTracking().OrderBy(k => k.Name).ToListAsync(ct);
        var printers = await db.KitchenPrinters.AsNoTracking().ToDictionaryAsync(p => p.Id, p => p.Name, ct);
        var categories = await db.Categories.AsNoTracking().Where(c => c.KitchenId != null).Select(c => new { c.Id, c.KitchenId }).ToListAsync(ct);

        return kitchens.Select(k => new KitchenDto(
            k.Id,
            k.Name,
            k.KitchenPrinterId,
            k.KitchenPrinterId is { } pid && printers.TryGetValue(pid, out var pname) ? pname : null,
            k.IsActive,
            categories.Where(c => c.KitchenId == k.Id).Select(c => c.Id).ToList())).ToList();
    }

    public async Task SaveKitchenAsync(int? id, string name, int? kitchenPrinterId, bool isActive, IReadOnlyCollection<int> categoryIds, CancellationToken ct = default)
    {
        Kitchen kitchen;
        if (id is { } kid)
        {
            kitchen = await db.Kitchens.FirstOrDefaultAsync(k => k.Id == kid, ct)
                ?? throw new DomainException("Printer.NotFound");
            kitchen.Update(name, kitchenPrinterId, isActive);
        }
        else
        {
            kitchen = Kitchen.Create(name, kitchenPrinterId, isActive);
            db.Kitchens.Add(kitchen);
        }

        await db.SaveChangesAsync(ct);

        var selected = categoryIds.Where(c => c > 0).ToHashSet();
        var affected = await db.Categories
            .Where(c => c.KitchenId == kitchen.Id || selected.Contains(c.Id))
            .ToListAsync(ct);

        foreach (var cat in affected)
        {
            cat.SetKitchen(selected.Contains(cat.Id) ? kitchen.Id : null);
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteKitchenAsync(int id, CancellationToken ct = default)
    {
        var categories = await db.Categories.Where(c => c.KitchenId == id).ToListAsync(ct);
        foreach (var cat in categories) cat.SetKitchen(null);

        var kitchen = await db.Kitchens.FirstOrDefaultAsync(k => k.Id == id, ct);
        if (kitchen is not null) db.Kitchens.Remove(kitchen);

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<CategoryPrinterRouteDto>> GetCategoryRoutesAsync(CancellationToken ct = default) =>
        await (
            from r in db.CategoryPrinterRoutes.AsNoTracking()
            join c in db.Categories.AsNoTracking() on r.CategoryId equals c.Id
            join p in db.KitchenPrinters.AsNoTracking() on r.KitchenPrinterId equals p.Id
            orderby c.Name
            select new CategoryPrinterRouteDto(r.CategoryId, c.Name, r.KitchenPrinterId, p.Name))
            .ToListAsync(ct);

    public async Task SaveCategoryRoutesAsync(IReadOnlyList<CategoryPrinterRouteInput> routes, CancellationToken ct = default)
    {
        var existing = await db.CategoryPrinterRoutes.ToListAsync(ct);
        if (existing.Count > 0) db.CategoryPrinterRoutes.RemoveRange(existing);

        var distinct = routes
            .Where(r => r.CategoryId > 0 && r.KitchenPrinterId > 0)
            .GroupBy(r => r.CategoryId)
            .Select(g => g.Last())
            .ToList();

        foreach (var route in distinct)
        {
            db.CategoryPrinterRoutes.Add(CategoryPrinterRoute.Create(route.CategoryId, route.KitchenPrinterId));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ProductPrinterRouteDto>> GetProductRoutesAsync(CancellationToken ct = default)
    {
        var printers = await db.KitchenPrinters.AsNoTracking().ToDictionaryAsync(p => p.Id, p => p.Name, ct);
        var products = await (
            from p in db.Products.AsNoTracking()
            join c in db.Categories.AsNoTracking() on p.CategoryId equals c.Id
            where p.IsActive
            orderby p.Name
            select new { p.Id, p.Name, CategoryName = c.Name, p.KitchenPrinterId })
            .ToListAsync(ct);

        return products.Select(p => new ProductPrinterRouteDto(
            p.Id,
            p.Name,
            p.CategoryName,
            p.KitchenPrinterId,
            p.KitchenPrinterId is { } pid && printers.TryGetValue(pid, out var pname) ? pname : null)).ToList();
    }

    public async Task SaveProductRoutesAsync(IReadOnlyList<ProductPrinterRouteInput> routes, CancellationToken ct = default)
    {
        var map = routes.GroupBy(r => r.ProductId).ToDictionary(g => g.Key, g => g.Last().KitchenPrinterId);
        var ids = map.Keys.ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id)).ToListAsync(ct);
        foreach (var product in products)
        {
            product.SetKitchenPrinter(map.GetValueOrDefault(product.Id));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateRoutingSettingsAsync(KitchenRoutingLevel level, bool printBackupReceipt, CancellationToken ct = default)
    {
        var settings = await db.BusinessSettings.FirstOrDefaultAsync(ct);
        if (settings is null) return;
        settings.UpdateKitchenRouting(level, printBackupReceipt);
        await db.SaveChangesAsync(ct);
        settingsProvider.Invalidate();
    }

    public async Task<IReadOnlyDictionary<int, ResolvedKitchenTarget?>> ResolveProductTargetsAsync(
        IEnumerable<int> productIds,
        KitchenRoutingLevel level,
        PrinterConfig? fallbackConfig,
        CancellationToken ct = default)
    {
        var ids = productIds.Distinct().ToList();
        var result = new Dictionary<int, ResolvedKitchenTarget?>();
        if (ids.Count == 0) return result;

        var printers = await db.KitchenPrinters.AsNoTracking()
            .Where(p => p.IsActive)
            .ToDictionaryAsync(p => p.Id, ct);

        var kitchens = await db.Kitchens.AsNoTracking()
            .Where(k => k.IsActive)
            .ToDictionaryAsync(k => k.Id, ct);

        var categories = await db.Categories.AsNoTracking()
            .ToDictionaryAsync(c => c.Id, ct);

        var categoryRoutes = await db.CategoryPrinterRoutes.AsNoTracking()
            .ToDictionaryAsync(r => r.CategoryId, r => r.KitchenPrinterId, ct);

        var products = await db.Products.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .Select(p => new { p.Id, p.CategoryId, p.KitchenPrinterId })
            .ToListAsync(ct);

        var fallbackTarget = fallbackConfig is not null ? new ResolvedKitchenTarget(fallbackConfig, string.Empty) : null;

        foreach (var p in products)
        {
            KitchenPrinter? chosen = null;
            var stationName = string.Empty;

            if (level == KitchenRoutingLevel.Product)
            {
                if (p.KitchenPrinterId is { } prodPid && printers.TryGetValue(prodPid, out var pp))
                {
                    chosen = pp;
                    stationName = pp.Name;
                }
            }
            else if (level == KitchenRoutingLevel.Kitchen)
            {
                if (categories.TryGetValue(p.CategoryId, out var cat)
                    && cat.KitchenId is { } kid
                    && kitchens.TryGetValue(kid, out var kitchen)
                    && kitchen.KitchenPrinterId is { } kPid
                    && printers.TryGetValue(kPid, out var kp))
                {
                    chosen = kp;
                    stationName = kitchen.Name;
                }
            }
            else
            {
                if (categoryRoutes.TryGetValue(p.CategoryId, out var catPid) && printers.TryGetValue(catPid, out var cp))
                {
                    chosen = cp;
                    stationName = cp.Name;
                }
            }

            result[p.Id] = chosen is not null
                ? new ResolvedKitchenTarget(new PrinterConfig(chosen.Mode, chosen.Target, chosen.PaperMm, Raster: true, KickDrawer: false), stationName)
                : fallbackTarget;
        }

        foreach (var id in ids)
        {
            result.TryAdd(id, fallbackTarget);
        }

        return result;
    }

    public async Task<IReadOnlyList<KitchenTicketPreviewDto>> PreviewSaleTicketsAsync(
        SaleDto sale,
        bool arabic,
        CancellationToken ct = default)
    {
        var settings = await settingsProvider.GetAsync(ct);
        return await BuildPreviewForSaleAsync(sale, settings.KitchenRoutingLevel, settings.PrintBackupReceipt, settings.PrinterTarget, arabic, ct);
    }

    public async Task<IReadOnlyList<KitchenTicketPreviewDto>> PreviewSampleTicketsAsync(
        KitchenRoutingLevel level,
        bool printBackupReceipt,
        bool arabic,
        CancellationToken ct = default)
    {
        var settings = await settingsProvider.GetAsync(ct);
        var activePrinters = await db.KitchenPrinters.AsNoTracking().Where(p => p.IsActive).ToDictionaryAsync(p => p.Id, ct);
        var activeKitchens = await db.Kitchens.AsNoTracking().Where(k => k.IsActive).OrderBy(k => k.Id).ToListAsync(ct);
        var categories = await db.Categories.AsNoTracking().ToListAsync(ct);
        var categoryRoutes = await db.CategoryPrinterRoutes.AsNoTracking().ToDictionaryAsync(r => r.CategoryId, r => r.KitchenPrinterId, ct);
        var dbProducts = await db.Products.AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Unit)
            .OrderBy(p => p.Id)
            .Take(30)
            .ToListAsync(ct);

        var sampleItems = new List<SaleItemDto>();
        if (level == KitchenRoutingLevel.Kitchen && activeKitchens.Count > 0)
        {
            foreach (var k in activeKitchens)
            {
                var catIds = categories.Where(c => c.KitchenId == k.Id).Select(c => c.Id).ToHashSet();
                var prod = dbProducts.FirstOrDefault(p => catIds.Contains(p.CategoryId));
                if (prod is not null)
                {
                    sampleItems.Add(new SaleItemDto(
                        prod.Id,
                        prod.Name,
                        prod.Sku,
                        prod.Unit?.Symbol ?? "قطعة",
                        sampleItems.Count == 0 ? 2m : 1m,
                        prod.SellingPrice.Amount,
                        0m,
                        prod.SellingPrice.Amount,
                        0m,
                        sampleItems.Count == 0 ? (arabic ? "بدون كاتشب" : "No ketchup") : null));
                }
            }
        }
        else if (level == KitchenRoutingLevel.Category && categoryRoutes.Count > 0)
        {
            foreach (var catId in categoryRoutes.Keys)
            {
                var prod = dbProducts.FirstOrDefault(p => p.CategoryId == catId);
                if (prod is not null)
                {
                    sampleItems.Add(new SaleItemDto(
                        prod.Id,
                        prod.Name,
                        prod.Sku,
                        prod.Unit?.Symbol ?? "قطعة",
                        1m,
                        prod.SellingPrice.Amount,
                        0m,
                        prod.SellingPrice.Amount,
                        0m,
                        sampleItems.Count == 0 ? (arabic ? "سبايسي" : "Spicy") : null));
                }
            }
        }
        else if (level == KitchenRoutingLevel.Product)
        {
            foreach (var prod in dbProducts.Where(p => p.KitchenPrinterId != null).Take(4))
            {
                sampleItems.Add(new SaleItemDto(
                    prod.Id,
                    prod.Name,
                    prod.Sku,
                    prod.Unit?.Symbol ?? "قطعة",
                    1m,
                    prod.SellingPrice.Amount,
                    0m,
                    prod.SellingPrice.Amount,
                    0m));
            }
        }

        if (sampleItems.Count > 0)
        {
            var realSampleSale = BuildDummySale(sampleItems, arabic);
            return await BuildPreviewForSaleAsync(realSampleSale, level, printBackupReceipt, settings.PrinterTarget, arabic, ct);
        }

        // Demo multi-station preview when no routes/products are linked yet so the user immediately sees the exact roll design.
        var demoItems = new List<(string Station, string? Printer, SaleItemDto Item)>
        {
            (
                arabic ? "مطبخ المشويات" : "Grill Kitchen",
                activePrinters.Values.FirstOrDefault()?.Name,
                new SaleItemDto(1, arabic ? "فرخة مشوية على الفحم" : "Charcoal Grilled Chicken", "CHK", "قطعة", 1m, 180m, 0m, 180m, 0m, arabic ? "بدون توم + عيش زيادة" : "No garlic")
            ),
            (
                arabic ? "مطبخ البيتزا والكريب" : "Pizza & Crepe Kitchen",
                activePrinters.Values.Skip(1).FirstOrDefault()?.Name,
                new SaleItemDto(2, arabic ? "بيتزا مارجريتا وسط" : "Margherita Pizza", "PZ", "قطعة", 2m, 140m, 0m, 280m, 0m, arabic ? "جبنة زيادة" : "Extra cheese")
            ),
            (
                arabic ? "مطبخ البار" : "Bar Station",
                activePrinters.Values.Skip(2).FirstOrDefault()?.Name,
                new SaleItemDto(3, arabic ? "كنز بيبسي" : "Pepsi Can", "PEP", "قطعة", 2m, 25m, 0m, 50m, 0m, arabic ? "بارد" : "Cold")
            ),
        };

        var demoSale = BuildDummySale(demoItems.Select(x => x.Item).ToList(), arabic);
        var tickets = new List<KitchenTicketPreviewDto>();
        foreach (var g in demoItems.GroupBy(x => (x.Station, x.Printer)))
        {
            var doc = ReceiptDocumentFactory.KitchenFromSaleItems(
                demoSale,
                g.Select(x => x.Item).ToList(),
                arabic,
                stationName: g.Key.Station);
            tickets.Add(new KitchenTicketPreviewDto(g.Key.Station, g.Key.Printer, null, false, doc));
        }

        if (printBackupReceipt)
        {
            var backupDoc = ReceiptDocumentFactory.BackupFromSale(demoSale, arabic);
            tickets.Add(new KitchenTicketPreviewDto(
                arabic ? "باكاب تجميع (للمُجمّع)" : "Backup Receipt (Expeditor)",
                arabic ? "طابعة الكاشير" : "Cashier Printer",
                settings.PrinterTarget,
                true,
                backupDoc));
        }

        return tickets;
    }

    private async Task<IReadOnlyList<KitchenTicketPreviewDto>> BuildPreviewForSaleAsync(
        SaleDto sale,
        KitchenRoutingLevel level,
        bool printBackupReceipt,
        string? cashierPrinterTarget,
        bool arabic,
        CancellationToken ct)
    {
        if (sale.Items.Count == 0)
        {
            return [];
        }

        var printers = await db.KitchenPrinters.AsNoTracking().Where(p => p.IsActive).ToDictionaryAsync(p => p.Id, ct);
        var kitchens = await db.Kitchens.AsNoTracking().Where(k => k.IsActive).ToDictionaryAsync(k => k.Id, ct);
        var categories = await db.Categories.AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        var categoryRoutes = await db.CategoryPrinterRoutes.AsNoTracking().ToDictionaryAsync(r => r.CategoryId, r => r.KitchenPrinterId, ct);

        var productIds = sale.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .Select(p => new { p.Id, p.CategoryId, p.KitchenPrinterId })
            .ToDictionaryAsync(p => p.Id, ct);

        var defaultStation = arabic ? "تذكرة تحضير" : "Kitchen";
        var itemStations = new List<(string Station, string? PrinterName, string? PrinterTarget, SaleItemDto Item)>();

        foreach (var item in sale.Items)
        {
            var station = defaultStation;
            string? printerName = null;
            string? printerTarget = null;

            if (products.TryGetValue(item.ProductId, out var p))
            {
                if (level == KitchenRoutingLevel.Product && p.KitchenPrinterId is { } prodPid && printers.TryGetValue(prodPid, out var pp))
                {
                    station = pp.Name;
                    printerName = pp.Name;
                    printerTarget = pp.Target;
                }
                else if (level == KitchenRoutingLevel.Kitchen && categories.TryGetValue(p.CategoryId, out var cat) && cat.KitchenId is { } kid && kitchens.TryGetValue(kid, out var kitchen))
                {
                    station = kitchen.Name;
                    if (kitchen.KitchenPrinterId is { } kPid && printers.TryGetValue(kPid, out var kp))
                    {
                        printerName = kp.Name;
                        printerTarget = kp.Target;
                    }
                }
                else if (level == KitchenRoutingLevel.Category && categoryRoutes.TryGetValue(p.CategoryId, out var catPid) && printers.TryGetValue(catPid, out var cp))
                {
                    station = cp.Name;
                    printerName = cp.Name;
                    printerTarget = cp.Target;
                }
            }

            itemStations.Add((station, printerName, printerTarget, item));
        }

        var output = new List<KitchenTicketPreviewDto>();
        foreach (var group in itemStations.GroupBy(x => (x.Station, x.PrinterName, x.PrinterTarget)))
        {
            var doc = ReceiptDocumentFactory.KitchenFromSaleItems(
                sale,
                group.Select(x => x.Item).ToList(),
                arabic,
                stationName: group.Key.Station);
            output.Add(new KitchenTicketPreviewDto(group.Key.Station, group.Key.PrinterName, group.Key.PrinterTarget, false, doc));
        }

        if (printBackupReceipt)
        {
            var backupDoc = ReceiptDocumentFactory.BackupFromSale(sale, arabic);
            output.Add(new KitchenTicketPreviewDto(
                arabic ? "باكاب تجميع (للمُجمّع)" : "Backup Receipt (Expeditor)",
                arabic ? "طابعة الكاشير" : "Cashier Printer",
                cashierPrinterTarget,
                true,
                backupDoc));
        }

        return output;
    }

    private static SaleDto BuildDummySale(IReadOnlyList<SaleItemDto> items, bool arabic) => new(
        Id: 105,
        Number: "INV-0105",
        CreatedAtUtc: DateTime.UtcNow,
        ShiftId: 1,
        CashierName: arabic ? "كاشير الصالة" : "Cashier",
        CustomerId: null,
        CustomerName: null,
        WarehouseName: arabic ? "الرئيسي" : "Main",
        Subtotal: items.Sum(i => i.LineTotal),
        LineDiscounts: 0m,
        InvoiceDiscount: 0m,
        TaxRate: 0m,
        TaxAmount: 0m,
        Total: items.Sum(i => i.LineTotal),
        ChangeGiven: 0m,
        Status: SaleStatus.Completed,
        ReturnedTotal: 0m,
        Items: items,
        Payments: [new SalePaymentDto(PaymentMethod.Cash, items.Sum(i => i.LineTotal))],
        Returns: [],
        ReceiptSequence: 105,
        OrderType: OrderType.DineIn,
        TableName: arabic ? "الدور الأول - طاولة 4" : "Floor 1 - Table 4");
}
