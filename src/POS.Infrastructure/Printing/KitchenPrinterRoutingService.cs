using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Printing;
using POS.Application.Modules.Settings;
using POS.Domain.Common;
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
}
