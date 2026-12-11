using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Common;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Expenses.Commands.RejectExpense;

public sealed class RejectExpenseCommandHandler(IExpensesRepository expenses, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    : IRequestHandler<RejectExpenseCommand, Result>
{
    public async Task<Result> Handle(RejectExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await expenses.GetExpenseAsync(request.ExpenseId, cancellationToken) ?? throw new DomainException(ExpenseErrors.NotFound);
        expense.Reject(currentUser.UserName);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
