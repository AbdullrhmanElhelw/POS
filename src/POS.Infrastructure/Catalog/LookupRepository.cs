using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Domain.Catalog;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Catalog;

public sealed class LookupRepository(PosDbContext db) : ILookupRepository
{
    public async Task<IReadOnlyList<LookupRow>> ListAsync(LookupKind kind, CancellationToken cancellationToken) => kind switch
    {
        LookupKind.Category => await ListCategoriesAsync(cancellationToken),
        LookupKind.Brand => await db.Brands.AsNoTracking().OrderBy(b => b.Name)
            .Select(b => new LookupRow(b.Id, b.Name, null, db.Products.Count(p => p.BrandId == b.Id)))
            .ToListAsync(cancellationToken),
        _ => await db.Units.AsNoTracking().OrderBy(u => u.Name)
            .Select(u => new LookupRow(u.Id, u.Name, u.Symbol, db.Products.Count(p => p.UnitId == u.Id)))
            .ToListAsync(cancellationToken),
    };

    private async Task<IReadOnlyList<LookupRow>> ListCategoriesAsync(CancellationToken cancellationToken)
    {
        var rows = await db.Categories.AsNoTracking()
            .Select(c => new { c.Id, c.Name, c.ParentCategoryId, Count = db.Products.Count(p => p.CategoryId == c.Id) })
            .ToListAsync(cancellationToken);
        var names = rows.ToDictionary(r => r.Id, r => r.Name);
        return rows
            .Select(r => new LookupRow(r.Id, r.Name, null, r.Count, r.ParentCategoryId,
                r.ParentCategoryId is { } parent && names.TryGetValue(parent, out var parentName) ? parentName : null))
            .OrderBy(r => r.ParentName ?? r.Name).ThenBy(r => r.ParentName is null ? 0 : 1).ThenBy(r => r.Name)
            .ToList();
    }

    public async Task<bool> ParentIsValidAsync(int? id, int parentId, CancellationToken cancellationToken)
    {
        if (id == parentId)
        {
            return false;
        }

        var parent = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == parentId, cancellationToken);
        if (parent is null || parent.ParentCategoryId is not null)
        {
            return false;
        }

        return id is null || !await db.Categories.AnyAsync(c => c.ParentCategoryId == id, cancellationToken);
    }

    public Task<bool> NameExistsAsync(LookupKind kind, string name, int? excludeId, CancellationToken cancellationToken) => kind switch
    {
        LookupKind.Category => db.Categories.AnyAsync(c => c.Name == name && c.Id != excludeId, cancellationToken),
        LookupKind.Brand => db.Brands.AnyAsync(b => b.Name == name && b.Id != excludeId, cancellationToken),
        _ => db.Units.AnyAsync(u => u.Name == name && u.Id != excludeId, cancellationToken),
    };

    public async Task<bool> SaveAsync(LookupKind kind, int? id, string name, string? symbol, CancellationToken cancellationToken, int? parentId = null)
    {
        switch (kind)
        {
            case LookupKind.Category:
                if (id is null)
                {
                    db.Categories.Add(Category.Create(name, parentId));
                    return true;
                }

                var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
                category?.Rename(name);
                category?.SetParent(parentId);
                return category is not null;
            case LookupKind.Brand:
                if (id is null)
                {
                    db.Brands.Add(Brand.Create(name));
                    return true;
                }

                var brand = await db.Brands.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
                brand?.Rename(name);
                return brand is not null;
            default:
                if (id is null)
                {
                    db.Units.Add(Unit.Create(name, symbol ?? string.Empty));
                    return true;
                }

                var unit = await db.Units.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
                unit?.Update(name, symbol ?? string.Empty);
                return unit is not null;
        }
    }

    public async Task<bool> IsInUseAsync(LookupKind kind, int id, CancellationToken cancellationToken) => kind switch
    {
        LookupKind.Category => await db.Products.AnyAsync(p => p.CategoryId == id, cancellationToken)
            || await db.Categories.AnyAsync(c => c.ParentCategoryId == id, cancellationToken),
        LookupKind.Brand => await db.Products.AnyAsync(p => p.BrandId == id, cancellationToken),
        _ => await db.Products.AnyAsync(p => p.UnitId == id, cancellationToken),
    };

    public async Task<bool> RemoveAsync(LookupKind kind, int id, CancellationToken cancellationToken)
    {
        object? entity = kind switch
        {
            LookupKind.Category => await db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken),
            LookupKind.Brand => await db.Brands.FirstOrDefaultAsync(b => b.Id == id, cancellationToken),
            _ => await db.Units.FirstOrDefaultAsync(u => u.Id == id, cancellationToken),
        };

        if (entity is null)
        {
            return false;
        }

        db.Remove(entity);
        return true;
    }
}
