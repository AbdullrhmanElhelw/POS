using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Inventory.Stock.Queries.SearchStockMovements;

public sealed class SearchStockMovementsQueryHandler(IInventoryRepository repository)
    : IRequestHandler<SearchStockMovementsQuery, Result<PagedResult<StockMovementDto>>>
{
    public async Task<Result<PagedResult<StockMovementDto>>> Handle(SearchStockMovementsQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchStockMovementsQuery.MaxPageSize),
        };

        return Result<PagedResult<StockMovementDto>>.Success(await repository.SearchMovementsAsync(normalized, cancellationToken));
    }
}
