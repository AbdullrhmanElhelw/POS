using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Sales.Sales.Queries.SearchSales;

public sealed class SearchSalesQueryHandler(ISalesRepository repository)
    : IRequestHandler<SearchSalesQuery, Result<PagedResult<SaleListItemDto>>>
{
    public async Task<Result<PagedResult<SaleListItemDto>>> Handle(SearchSalesQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchSalesQuery.MaxPageSize),
        };

        return Result<PagedResult<SaleListItemDto>>.Success(await repository.SearchSalesAsync(normalized, cancellationToken));
    }
}
