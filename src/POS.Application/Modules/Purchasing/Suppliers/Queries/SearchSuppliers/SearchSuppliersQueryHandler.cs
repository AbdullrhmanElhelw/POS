using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Purchasing.Suppliers.Queries.SearchSuppliers;

public sealed class SearchSuppliersQueryHandler(IPurchasingRepository repository)
    : IRequestHandler<SearchSuppliersQuery, Result<PagedResult<SupplierDto>>>
{
    public async Task<Result<PagedResult<SupplierDto>>> Handle(SearchSuppliersQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchSuppliersQuery.MaxPageSize),
        };

        return Result<PagedResult<SupplierDto>>.Success(await repository.SearchSuppliersAsync(normalized, cancellationToken));
    }
}
