using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;

public sealed class CreateExpenseCategoryCommandHandler(IExpensesRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateExpenseCategoryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateExpenseCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = ExpenseCategory.Create(request.Name);
        repository.AddCategory(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(category.Id);
    }
}
