using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Expenses.Commands.RejectExpense;

public sealed record RejectExpenseCommand(int ExpenseId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.ExpensesApprove;
}
