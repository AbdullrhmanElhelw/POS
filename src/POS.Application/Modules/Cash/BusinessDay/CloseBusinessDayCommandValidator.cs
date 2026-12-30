using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.BusinessDay;

public sealed class CloseBusinessDayCommandValidator : AbstractValidator<CloseBusinessDayCommand>
{
    public CloseBusinessDayCommandValidator()
    {
        RuleFor(x => x.ShiftId).GreaterThan(0).WithMessage(CashErrors.ShiftNotFound);
        RuleFor(x => x.CountedAmount).GreaterThanOrEqualTo(0).WithMessage(CashErrors.CountedInvalid);
    }
}
