using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Expenses.Categories.Queries.ListExpenseCategories;

public sealed class ListExpenseCategoriesQueryHandler(IExpensesRepository repository)
    : IRequestHandler<ListExpenseCategoriesQuery, Result<IReadOnlyList<ExpenseCategoryDto>>>
{
    public async Task<Result<IReadOnlyList<ExpenseCategoryDto>>> Handle(ListExpenseCategoriesQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyList<ExpenseCategoryDto>>.Success(await repository.ListCategoriesAsync(request.IncludeInactive, cancellationToken));
}
