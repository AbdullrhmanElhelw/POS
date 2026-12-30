using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Sales;
using POS.Domain.Cash;
using POS.Domain.Common;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Expenses.Commands.ApproveExpense;

public sealed class ApproveExpenseCommandHandler(
    IExpensesRepository expenses, ICashRepository cash, ISalesSettings settings, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<ApproveExpenseCommand, Result>
{
    public async Task<Result> Handle(ApproveExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await expenses.GetExpenseAsync(request.ExpenseId, cancellationToken) ?? throw new DomainException(ExpenseErrors.NotFound);
        var userId = currentUser.UserId ?? throw new DomainException(CashErrors.UserRequired);

        CashShift? shift = null;
        if (expense.Method == ExpenseMethod.Cash)
        {
            var business = await settings.GetAsync(cancellationToken);
            var shiftId = await cash.ResolveActiveShiftIdAsync(userId, business.WorkMode, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
            shift = await cash.GetShiftAsync(shiftId, cancellationToken) ?? throw new DomainException(CashErrors.NoOpenShift);
        }

        expense.Approve(currentUser.UserName, shift?.Id);
        shift?.Record(CashMovementType.Expense, expense.Amount, expense.Description, null, userId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
