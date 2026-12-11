using POS.Application.Common.Messaging;
using POS.Domain.Expenses;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;

public sealed record RecordExpenseCommand : ICommand<int>, IRequirePermission
{
    public int CategoryId { get; init; }
    public decimal Amount { get; init; }
    public DateTime ExpenseDate { get; init; } = DateTime.Today;
    public ExpenseMethod Method { get; init; } = ExpenseMethod.Cash;
    public string? Description { get; init; }

    string IRequirePermission.Permission => Permissions.ExpensesCreate;
}
