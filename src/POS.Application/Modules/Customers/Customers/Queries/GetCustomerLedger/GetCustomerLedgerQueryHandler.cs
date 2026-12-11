using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Customers.Customers.Queries.GetCustomerLedger;

public sealed class GetCustomerLedgerQueryHandler(ICustomersRepository repository)
    : IRequestHandler<GetCustomerLedgerQuery, Result<PagedResult<LedgerEntryDto>>>
{
    public async Task<Result<PagedResult<LedgerEntryDto>>> Handle(GetCustomerLedgerQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, GetCustomerLedgerQuery.MaxPageSize);
        return Result<PagedResult<LedgerEntryDto>>.Success(
            await repository.GetLedgerAsync(request.CustomerId, page, pageSize, cancellationToken));
    }
}
