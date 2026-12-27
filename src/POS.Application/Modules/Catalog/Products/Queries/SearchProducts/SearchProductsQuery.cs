using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Queries.SearchProducts;

public sealed record SearchProductsQuery : IQuery<PagedResult<ProductDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public int? CategoryId { get; init; }
    public int? BrandId { get; init; }
    public bool IncludeInactive { get; init; }
    public bool OnlySellable { get; init; }
    public ProductSortField SortBy { get; init; } = ProductSortField.Name;
    public bool SortDescending { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.ProductsView;
}
