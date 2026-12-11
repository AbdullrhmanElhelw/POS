using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Commands.CloseShift;

public sealed class CloseShiftCommandValidator : AbstractValidator<CloseShiftCommand>
{
    public CloseShiftCommandValidator()
    {
        RuleFor(x => x.CountedAmount).GreaterThanOrEqualTo(0).WithMessage(CashErrors.CountedInvalid);
    }
}
