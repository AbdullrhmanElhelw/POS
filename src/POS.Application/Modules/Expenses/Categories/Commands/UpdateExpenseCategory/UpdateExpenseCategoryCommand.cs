using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Categories.Commands.UpdateExpenseCategory;

public sealed record UpdateExpenseCategoryCommand(int Id, string Name) : ICommand, IRequirePermission
{
    public string Permission => Permissions.ExpensesManageCategories;
}
