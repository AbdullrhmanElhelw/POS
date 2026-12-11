using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Categories.Commands.SetExpenseCategoryActive;

public sealed class SetExpenseCategoryActiveCommandHandler(IExpensesRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SetExpenseCategoryActiveCommand, Result>
{
    public async Task<Result> Handle(SetExpenseCategoryActiveCommand request, CancellationToken cancellationToken)
    {
        var category = await repository.GetCategoryAsync(request.Id, cancellationToken);
        if (category is null)
        {
            return Result.Failure(ExpenseErrors.CategoryNotFound);
        }

        category.SetActive(request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
