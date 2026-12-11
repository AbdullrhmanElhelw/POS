using FluentValidation;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.CreateSale;

public sealed class CreateSaleCommandValidator : AbstractValidator<CreateSaleCommand>
{
    public CreateSaleCommandValidator()
    {
        RuleFor(x => x.Lines).NotEmpty().WithMessage(SalesErrors.LinesRequired);
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.Quantity).GreaterThan(0).WithMessage(SalesErrors.QuantityInvalid);
            line.RuleFor(l => l.Discount).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.LineDiscountInvalid);
        });
        RuleFor(x => x.InvoiceDiscount).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.InvoiceDiscountInvalid);
        RuleFor(x => x.CashTendered).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.PaymentInvalid);
        RuleFor(x => x.CardAmount).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.PaymentInvalid);
        RuleFor(x => x.CreditAmount).GreaterThanOrEqualTo(0).WithMessage(SalesErrors.PaymentInvalid);
    }
}
