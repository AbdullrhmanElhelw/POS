using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Printing.Commands;

public sealed class PrintBusinessDaySummaryCommandValidator : AbstractValidator<PrintBusinessDaySummaryCommand>
{
    public PrintBusinessDaySummaryCommandValidator()
    {
        RuleFor(x => x.ShiftId).GreaterThan(0).WithMessage(CashErrors.ShiftNotFound);
    }
}
