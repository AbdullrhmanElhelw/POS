using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Shifts.Commands.OpenShift;

public sealed class OpenShiftCommandValidator : AbstractValidator<OpenShiftCommand>
{
    public OpenShiftCommandValidator()
    {
        RuleFor(x => x.OpeningAmount).GreaterThanOrEqualTo(0).WithMessage(CashErrors.OpeningInvalid);
    }
}
