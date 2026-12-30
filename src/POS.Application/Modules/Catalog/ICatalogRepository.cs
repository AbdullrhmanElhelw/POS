using POS.Application.Common.Paging;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Catalog.Products.Recipes;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog;

/// <summary>Persistence contract owned by the Catalog module and implemented by Infrastructure.</summary>
public interface ICatalogRepository
{
    Task<Product?> GetProductAsync(int id, CancellationToken cancellationToken);

    Task<Product?> GetProductWithRecipeAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetProductsByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<ProductRecipeDto?> GetProductRecipeAsync(int id, CancellationToken cancellationToken);

    Task<ProductDto?> GetProductDtoAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<ProductDto>> SearchProductsAsync(SearchProductsQuery query, CancellationToken cancellationToken);

    Task<bool> SkuExistsAsync(string sku, int? excludeProductId, CancellationToken cancellationToken);

    Task<bool> BarcodeExistsAsync(string barcode, int? excludeProductId, CancellationToken cancellationToken);

    Task<bool> CategoryExistsAsync(int id, CancellationToken cancellationToken);

    Task<bool> BrandExistsAsync(int id, CancellationToken cancellationToken);

    Task<bool> UnitExistsAsync(int id, CancellationToken cancellationToken);

    Task<CatalogLookups> GetLookupsAsync(CancellationToken cancellationToken);

    void AddProduct(Product product);

    Task<bool> IsProductInUseAsync(int productId, CancellationToken cancellationToken);

    void RemoveProduct(Product product);
}
