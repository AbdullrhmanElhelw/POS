using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Categories.Commands.SetExpenseCategoryActive;

public sealed record SetExpenseCategoryActiveCommand(int Id, bool IsActive) : ICommand, IRequirePermission
{
    public string Permission => Permissions.ExpensesManageCategories;
}
