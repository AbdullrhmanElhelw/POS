using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Cash.Shifts.Queries.SearchShifts;

public sealed class SearchShiftsQueryHandler(ICashRepository repository)
    : IRequestHandler<SearchShiftsQuery, Result<PagedResult<CashShiftDto>>>
{
    public async Task<Result<PagedResult<CashShiftDto>>> Handle(SearchShiftsQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchShiftsQuery.MaxPageSize),
        };

        return Result<PagedResult<CashShiftDto>>.Success(await repository.SearchShiftsAsync(normalized, cancellationToken));
    }
}
