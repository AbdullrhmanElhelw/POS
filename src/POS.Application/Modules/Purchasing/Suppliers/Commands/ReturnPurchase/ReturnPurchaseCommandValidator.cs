using FluentValidation;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.ReturnPurchase;

public sealed class ReturnPurchaseCommandValidator : AbstractValidator<ReturnPurchaseCommand>
{
    public ReturnPurchaseCommandValidator()
    {
        RuleFor(x => x.Lines).NotEmpty().WithMessage(PurchasingErrors.ReturnLinesRequired);
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.Quantity).GreaterThan(0).WithMessage(PurchasingErrors.ReturnQuantityInvalid);
            line.RuleFor(l => l.UnitCost).GreaterThanOrEqualTo(0).WithMessage(PurchasingErrors.ReturnCostInvalid);
        });
        RuleFor(x => x.Reason).MaximumLength(PurchaseReturn.ReasonMaxLength).WithMessage(PurchasingErrors.ReturnReasonTooLong);
    }
}
