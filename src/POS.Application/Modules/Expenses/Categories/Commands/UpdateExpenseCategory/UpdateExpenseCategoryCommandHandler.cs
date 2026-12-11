using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Categories.Commands.UpdateExpenseCategory;

public sealed class UpdateExpenseCategoryCommandHandler(IExpensesRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateExpenseCategoryCommand, Result>
{
    public async Task<Result> Handle(UpdateExpenseCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await repository.GetCategoryAsync(request.Id, cancellationToken);
        if (category is null)
        {
            return Result.Failure(ExpenseErrors.CategoryNotFound);
        }

        category.Rename(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
