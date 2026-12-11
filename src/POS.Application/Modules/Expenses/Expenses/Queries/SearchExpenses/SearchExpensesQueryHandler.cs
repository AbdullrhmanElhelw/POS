using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;

public sealed class SearchExpensesQueryHandler(IExpensesRepository repository) : IRequestHandler<SearchExpensesQuery, Result<ExpensePage>>
{
    public async Task<Result<ExpensePage>> Handle(SearchExpensesQuery request, CancellationToken cancellationToken)
    {
        var normalized = request with
        {
            Term = string.IsNullOrWhiteSpace(request.Term) ? null : request.Term.Trim(),
            Page = Math.Max(1, request.Page),
            PageSize = Math.Clamp(request.PageSize, 1, SearchExpensesQuery.MaxPageSize),
        };

        return Result<ExpensePage>.Success(await repository.SearchExpensesAsync(normalized, cancellationToken));
    }
}
