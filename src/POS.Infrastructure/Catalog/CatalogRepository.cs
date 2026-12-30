using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Catalog;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Catalog.Products.Recipes;
using POS.Domain.Catalog;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Catalog;

public sealed class CatalogRepository(PosDbContext db) : ICatalogRepository
{
    public Task<Product?> GetProductAsync(int id, CancellationToken cancellationToken) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Product?> GetProductWithRecipeAsync(int id, CancellationToken cancellationToken) =>
        db.Products.Include(p => p.RecipeItems).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetProductsByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken) =>
        await db.Products.AsNoTracking().Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);

    public async Task<ProductRecipeDto?> GetProductRecipeAsync(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new { p.Id, p.Name, SellingPrice = p.SellingPrice.Amount, PurchaseCost = p.PurchaseCost.Amount })
            .FirstOrDefaultAsync(cancellationToken);
        if (product is null)
        {
            return null;
        }

        var items = await db.ProductRecipeItems.AsNoTracking()
            .Where(r => r.ProductId == id)
            .OrderBy(r => r.Id)
            .Select(r => new RecipeItemDto(
                r.IngredientProductId,
                r.IngredientProduct!.Name,
                r.IngredientProduct.Unit != null ? r.IngredientProduct.Unit.Symbol : string.Empty,
                r.IngredientProduct.PurchaseCost.Amount,
                r.Quantity))
            .ToListAsync(cancellationToken);

        var calculatedCost = decimal.Round(items.Sum(i => i.IngredientUnitCost * i.Quantity), 4, MidpointRounding.AwayFromZero);
        return new ProductRecipeDto(product.Id, product.Name, product.SellingPrice, product.PurchaseCost, calculatedCost, items);
    }

    public Task<ProductDto?> GetProductDtoAsync(int id, CancellationToken cancellationToken) =>
        ProjectToDto(db.Products.AsNoTracking().Where(p => p.Id == id)).FirstOrDefaultAsync(cancellationToken);

    public async Task<PagedResult<ProductDto>> SearchProductsAsync(SearchProductsQuery query, CancellationToken cancellationToken)
    {
        var products = db.Products.AsNoTracking();

        if (!query.IncludeInactive)
        {
            products = products.Where(p => p.IsActive);
        }

        if (query.OnlySellable)
        {
            products = products.Where(p => p.Type == ProductType.Sellable);
        }

        if (query.CategoryId is { } categoryId)
        {
            products = products.Where(p => p.CategoryId == categoryId);
        }

        if (query.BrandId is { } brandId)
        {
            products = products.Where(p => p.BrandId == brandId);
        }

        if (query.Term is { } term)
        {
            products = products.Where(p =>
                p.Name.Contains(term) || p.Sku.Contains(term) || (p.Barcode != null && p.Barcode.Contains(term)) || (p.ExtraBarcodes != null && p.ExtraBarcodes.Contains(term)));
        }

        var totalCount = await products.CountAsync(cancellationToken);

        var items = await ProjectToDto(ApplySort(products, query))
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>(items, totalCount, query.Page, query.PageSize);
    }

    public Task<bool> SkuExistsAsync(string sku, int? excludeProductId, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(sku)
            ? Task.FromResult(false)
            : db.Products.AnyAsync(p => p.Sku == sku && p.Id != excludeProductId, cancellationToken);

    public Task<bool> BarcodeExistsAsync(string barcode, int? excludeProductId, CancellationToken cancellationToken) =>
        db.Products.AnyAsync(p => p.Id != excludeProductId && (p.Barcode == barcode || (p.ExtraBarcodes != null && p.ExtraBarcodes.Contains(";" + barcode + ";"))), cancellationToken);

    public Task<bool> CategoryExistsAsync(int id, CancellationToken cancellationToken) =>
        db.Categories.AnyAsync(c => c.Id == id, cancellationToken);

    public Task<bool> BrandExistsAsync(int id, CancellationToken cancellationToken) =>
        db.Brands.AnyAsync(b => b.Id == id, cancellationToken);

    public Task<bool> UnitExistsAsync(int id, CancellationToken cancellationToken) =>
        db.Units.AnyAsync(u => u.Id == id, cancellationToken);

    public async Task<CatalogLookups> GetLookupsAsync(CancellationToken cancellationToken)
    {
        var rawCategories = await db.Categories.AsNoTracking().Select(c => new { c.Id, c.Name, c.ParentCategoryId }).ToListAsync(cancellationToken);
        var categoryNames = rawCategories.ToDictionary(c => c.Id, c => c.Name);
        var categories = rawCategories
            .Select(c => new LookupItem(c.Id, c.ParentCategoryId is { } parent && categoryNames.TryGetValue(parent, out var parentName) ? $"{parentName} › {c.Name}" : c.Name))
            .OrderBy(c => c.Name).ToList();
        var brands = await db.Brands.AsNoTracking().OrderBy(b => b.Name)
            .Select(b => new LookupItem(b.Id, b.Name)).ToListAsync(cancellationToken);
        var units = await db.Units.AsNoTracking().OrderBy(u => u.Name)
            .Select(u => new LookupItem(u.Id, u.Name)).ToListAsync(cancellationToken);

        return new CatalogLookups(categories, brands, units);
    }

    public void AddProduct(Product product) => db.Products.Add(product);

    public async Task<bool> IsProductInUseAsync(int productId, CancellationToken cancellationToken) =>
        await db.SaleItems.AnyAsync(x => x.ProductId == productId, cancellationToken)
        || await db.StockMovements.AnyAsync(x => x.ProductId == productId, cancellationToken)
        || await db.PurchaseOrderItems.AnyAsync(x => x.ProductId == productId, cancellationToken)
        || await db.ProductRecipeItems.AnyAsync(x => x.ProductId == productId || x.IngredientProductId == productId, cancellationToken)
        || await db.TableOrderItems.AnyAsync(x => x.ProductId == productId, cancellationToken);

    public void RemoveProduct(Product product) => db.Products.Remove(product);

    private static IQueryable<Product> ApplySort(IQueryable<Product> products, SearchProductsQuery query)
    {
        var ordered = query.SortBy switch
        {
            ProductSortField.Sku => query.SortDescending ? products.OrderByDescending(p => p.Sku) : products.OrderBy(p => p.Sku),
            ProductSortField.Category => query.SortDescending ? products.OrderByDescending(p => p.Category!.Name) : products.OrderBy(p => p.Category!.Name),
            ProductSortField.SellingPrice => query.SortDescending ? products.OrderByDescending(p => p.SellingPrice.Amount) : products.OrderBy(p => p.SellingPrice.Amount),
            ProductSortField.PurchaseCost => query.SortDescending ? products.OrderByDescending(p => p.PurchaseCost.Amount) : products.OrderBy(p => p.PurchaseCost.Amount),
            _ => query.SortDescending ? products.OrderByDescending(p => p.Name) : products.OrderBy(p => p.Name),
        };

        // Id as a tiebreaker keeps paging stable.
        return ordered.ThenBy(p => p.Id);
    }

    private IQueryable<ProductDto> ProjectToDto(IQueryable<Product> query) =>
        query.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Sku,
            p.Barcode,
            p.Description,
            p.CategoryId,
            p.Category!.Name,
            p.BrandId,
            p.Brand != null ? p.Brand.Name : null,
            p.UnitId,
            p.Unit!.Symbol,
            p.PurchaseCost.Amount,
            p.SellingPrice.Amount,
            p.MinimumStock.Value,
            p.IsActive,
            p.ImageFileName,
            p.ExtraBarcodes,
            p.TaxRatePercent,
            p.DiscountAllowed,
            p.PackName,
            p.PackSize,
            p.Type,
            p.SellingPrice2,
            p.SellingPrice3,
            p.SellingPrice4,
            db.StockBalances.Where(b => b.ProductId == p.Id).Sum(b => (decimal?)b.Quantity) ?? 0m));
}
