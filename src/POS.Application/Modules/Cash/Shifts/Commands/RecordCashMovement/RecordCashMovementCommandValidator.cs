using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Commands.RecordCashMovement;

public sealed class RecordCashMovementCommandValidator : AbstractValidator<RecordCashMovementCommand>
{
    public RecordCashMovementCommandValidator()
    {
        RuleFor(x => x.Type).Must(type => type.IsManual()).WithMessage(CashErrors.MovementTypeInvalid);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage(CashErrors.MovementAmountInvalid);
        RuleFor(x => x.Reference).MaximumLength(CashMovement.TextMaxLength).WithMessage(CashErrors.MovementTextTooLong);
        RuleFor(x => x.Note).MaximumLength(CashMovement.TextMaxLength).WithMessage(CashErrors.MovementTextTooLong);
    }
}
