using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;

public sealed record CreateExpenseCategoryCommand(string Name) : ICommand<int>, IRequirePermission
{
    public string Permission => Permissions.ExpensesManageCategories;
}
