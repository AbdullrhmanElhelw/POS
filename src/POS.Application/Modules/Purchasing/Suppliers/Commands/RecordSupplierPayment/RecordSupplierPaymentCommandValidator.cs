using FluentValidation;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.RecordSupplierPayment;

public sealed class RecordSupplierPaymentCommandValidator : AbstractValidator<RecordSupplierPaymentCommand>
{
    public RecordSupplierPaymentCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage(PurchasingErrors.PaymentAmountInvalid);
        RuleFor(x => x.Method).MaximumLength(SupplierPayment.TextMaxLength).WithMessage(PurchasingErrors.PaymentTextTooLong);
        RuleFor(x => x.Reference).MaximumLength(SupplierPayment.TextMaxLength).WithMessage(PurchasingErrors.PaymentTextTooLong);
        RuleFor(x => x.Note).MaximumLength(SupplierPayment.TextMaxLength).WithMessage(PurchasingErrors.PaymentTextTooLong);
    }
}
