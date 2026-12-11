using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Purchasing.Orders.Queries.SearchPurchaseOrders;

public sealed class SearchPurchaseOrdersQueryHandler(IPurchasingRepository repository)
    : IRequestHandler<SearchPurchaseOrdersQuery, Result<PagedResult<PurchaseOrderDto>>>
{
    public async Task<Result<PagedResult<PurchaseOrderDto>>> Handle(SearchPurchaseOrdersQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchPurchaseOrdersQuery.MaxPageSize),
        };

        return Result<PagedResult<PurchaseOrderDto>>.Success(await repository.SearchOrdersAsync(normalized, cancellationToken));
    }
}
