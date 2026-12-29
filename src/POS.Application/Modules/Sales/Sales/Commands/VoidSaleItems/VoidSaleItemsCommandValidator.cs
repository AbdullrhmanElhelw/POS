using FluentValidation;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.VoidSaleItems;

/// <summary>Validates partial void requests before applying them to a sale.</summary>
public sealed class VoidSaleItemsCommandValidator : AbstractValidator<VoidSaleItemsCommand>
{
    public VoidSaleItemsCommandValidator()
    {
        RuleFor(x => x.SaleId).GreaterThan(0);
        RuleFor(x => x.Lines).Must(lines => lines.Any(l => l.Quantity > 0)).WithMessage(SalesErrors.ReturnNothing);
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).GreaterThan(0);
            line.RuleFor(l => l.Quantity).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.QuantityInvalid);
        });
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage(SalesErrors.VoidReasonRequired)
            .MaximumLength(SaleVoidItem.ReasonMaxLength).WithMessage(SalesErrors.VoidReasonTooLong);
    }
}
