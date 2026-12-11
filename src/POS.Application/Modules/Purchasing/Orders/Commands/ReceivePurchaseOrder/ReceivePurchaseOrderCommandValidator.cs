using FluentValidation;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Commands.ReceivePurchaseOrder;

public sealed class ReceivePurchaseOrderCommandValidator : AbstractValidator<ReceivePurchaseOrderCommand>
{
    public ReceivePurchaseOrderCommandValidator()
    {
        RuleFor(x => x.SupplierInvoiceNumber).MaximumLength(GoodsReceipt.InvoiceNumberMaxLength)
            .WithMessage(PurchasingErrors.InvoiceNumberTooLong);
        RuleFor(x => x.Lines).Must(lines => lines.Any(l => l.Quantity > 0)).WithMessage(PurchasingErrors.ReceiveNothing);
        RuleForEach(x => x.Lines).ChildRules(line =>
            line.RuleFor(l => l.Quantity).GreaterThanOrEqualTo(0).WithMessage(PurchasingErrors.OrderQuantityInvalid));
    }
}
