using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Catalog.Products.Queries.SearchProducts;

public sealed class SearchProductsQueryHandler(ICatalogRepository repository)
    : IRequestHandler<SearchProductsQuery, Result<PagedResult<ProductDto>>>
{
    public async Task<Result<PagedResult<ProductDto>>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchProductsQuery.MaxPageSize),
        };

        return Result<PagedResult<ProductDto>>.Success(await repository.SearchProductsAsync(normalized, cancellationToken));
    }
}
