using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.BusinessDay;

public sealed class StartBusinessDayCommandValidator : AbstractValidator<StartBusinessDayCommand>
{
    public StartBusinessDayCommandValidator()
    {
        RuleFor(x => x.OpeningAmount).GreaterThanOrEqualTo(0).WithMessage(CashErrors.OpeningInvalid);
    }
}
