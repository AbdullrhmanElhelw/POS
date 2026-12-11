using FluentValidation;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Categories.Commands.CreateExpenseCategory;

public sealed class CreateExpenseCategoryCommandValidator : AbstractValidator<CreateExpenseCategoryCommand>
{
    public CreateExpenseCategoryCommandValidator(IExpensesRepository repository)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage(ExpenseErrors.CategoryNameRequired)
            .MaximumLength(ExpenseCategory.NameMaxLength).WithMessage(ExpenseErrors.CategoryNameTooLong)
            .MustAsync(async (name, ct) => !await repository.CategoryNameExistsAsync(name.Trim(), null, ct)).WithMessage(ExpenseErrors.CategoryNameDuplicate);
    }
}
