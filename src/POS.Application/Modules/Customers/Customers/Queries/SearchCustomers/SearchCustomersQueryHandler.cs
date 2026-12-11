using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;

public sealed class SearchCustomersQueryHandler(ICustomersRepository repository)
    : IRequestHandler<SearchCustomersQuery, Result<PagedResult<CustomerDto>>>
{
    public async Task<Result<PagedResult<CustomerDto>>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchCustomersQuery.MaxPageSize),
        };

        return Result<PagedResult<CustomerDto>>.Success(await repository.SearchCustomersAsync(normalized, cancellationToken));
    }
}
