using FluentValidation;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Categories.Commands.UpdateExpenseCategory;

public sealed class UpdateExpenseCategoryCommandValidator : AbstractValidator<UpdateExpenseCategoryCommand>
{
    public UpdateExpenseCategoryCommandValidator(IExpensesRepository repository)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage(ExpenseErrors.CategoryNameRequired)
            .MaximumLength(ExpenseCategory.NameMaxLength).WithMessage(ExpenseErrors.CategoryNameTooLong)
            .MustAsync(async (command, name, ct) => !await repository.CategoryNameExistsAsync(name.Trim(), command.Id, ct)).WithMessage(ExpenseErrors.CategoryNameDuplicate);
    }
}
