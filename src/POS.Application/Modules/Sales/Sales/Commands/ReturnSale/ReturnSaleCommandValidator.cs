using FluentValidation;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.ReturnSale;

public sealed class ReturnSaleCommandValidator : AbstractValidator<ReturnSaleCommand>
{
    public ReturnSaleCommandValidator()
    {
        RuleFor(x => x.Lines).Must(lines => lines.Any(l => l.Quantity > 0)).WithMessage(SalesErrors.ReturnNothing);
        RuleForEach(x => x.Lines).ChildRules(line =>
            line.RuleFor(l => l.Quantity).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.QuantityInvalid));
        RuleFor(x => x.Method).IsInEnum();
        RuleFor(x => x.Reason).MaximumLength(SalesReturn.ReasonMaxLength).WithMessage(SalesErrors.ReturnReasonTooLong);
    }
}
