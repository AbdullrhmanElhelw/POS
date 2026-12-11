using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Expenses.Commands.ApproveExpense;

/// <summary>Approves a pending expense. A cash expense leaves the approver's open shift at that moment.</summary>
public sealed record ApproveExpenseCommand(int ExpenseId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.ExpensesApprove;
}
