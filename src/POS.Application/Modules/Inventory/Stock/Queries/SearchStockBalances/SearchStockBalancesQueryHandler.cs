using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Inventory.Stock.Queries.SearchStockBalances;

public sealed class SearchStockBalancesQueryHandler(IInventoryRepository repository)
    : IRequestHandler<SearchStockBalancesQuery, Result<PagedResult<StockBalanceDto>>>
{
    public async Task<Result<PagedResult<StockBalanceDto>>> Handle(SearchStockBalancesQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchStockBalancesQuery.MaxPageSize),
        };

        return Result<PagedResult<StockBalanceDto>>.Success(await repository.SearchBalancesAsync(normalized, cancellationToken));
    }
}
