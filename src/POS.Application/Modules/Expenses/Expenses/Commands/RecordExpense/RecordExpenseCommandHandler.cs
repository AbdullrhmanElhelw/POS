using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Inventory.Stock;
using POS.Application.Modules.Settings;
using POS.Domain.Cash;
using POS.Domain.Common;
using POS.Domain.Expenses;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;

/// <summary>Records an expense. A cash expense also leaves the cashier's drawer, in the same transaction.</summary>
public sealed class RecordExpenseCommandHandler(
    IExpensesRepository expenses,
    ICashRepository cash,
    IUnitOfWork unitOfWork,
    BusinessSettingsProvider settings,
    ICurrentUser currentUser) : IRequestHandler<RecordExpenseCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RecordExpenseCommand request, CancellationToken cancellationToken)
    {
        Expense? expense = null;
        var result = await ConcurrencyRetry.RunAsync(unitOfWork, async () => expense = await RecordAsync(request, cancellationToken), cancellationToken);
        return result.IsSuccess && expense is not null
            ? Result<int>.Success(expense.Id)
            : Result<int>.FromErrors(result.Errors);
    }

    private async Task<Expense> RecordAsync(RecordExpenseCommand request, CancellationToken cancellationToken)
    {
        var category = await expenses.GetCategoryAsync(request.CategoryId, cancellationToken)
            ?? throw new DomainException(ExpenseErrors.CategoryNotFound);

        var business = await settings.GetAsync(cancellationToken);
        var needsApproval = business.ExpensesNeedApproval
            && !currentUser.HasPermission(Permissions.ExpensesApprove);

        CashShift? shift = null;
        if (request.Method == ExpenseMethod.Cash && !needsApproval)
        {
            var userId = currentUser.UserId ?? throw new DomainException(CashErrors.UserRequired);
            var shiftId = await cash.ResolveActiveShiftIdAsync(userId, business.WorkMode, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
            shift = await cash.GetShiftAsync(shiftId, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
        }

        var expense = Expense.Record(
            category, request.Amount, request.ExpenseDate, request.Method, request.Description, shift?.Id, currentUser.UserId, currentUser.UserName, needsApproval);
        expenses.AddExpense(expense);
        shift?.Record(CashMovementType.Expense, expense.Amount, request.Description, category.Name, currentUser.UserId);
        return expense;
    }
}
