using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Categories.Queries.ListExpenseCategories;

public sealed record ListExpenseCategoriesQuery(bool IncludeInactive = true) : IQuery<IReadOnlyList<ExpenseCategoryDto>>, IRequirePermission
{
    public string Permission => Permissions.ExpensesView;
}
