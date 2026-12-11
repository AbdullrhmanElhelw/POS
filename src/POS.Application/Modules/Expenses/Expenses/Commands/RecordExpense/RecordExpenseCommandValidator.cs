using FluentValidation;
using POS.Domain.Expenses;

namespace POS.Application.Modules.Expenses.Expenses.Commands.RecordExpense;

public sealed class RecordExpenseCommandValidator : AbstractValidator<RecordExpenseCommand>
{
    public RecordExpenseCommandValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage(ExpenseErrors.CategoryNotFound);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage(ExpenseErrors.AmountInvalid);
        RuleFor(x => x.Description).NotEmpty().WithMessage(ExpenseErrors.DescriptionRequired)
            .MaximumLength(Expense.DescriptionMaxLength).WithMessage(ExpenseErrors.DescriptionTooLong);
        RuleFor(x => x.Method).IsInEnum();
    }
}
