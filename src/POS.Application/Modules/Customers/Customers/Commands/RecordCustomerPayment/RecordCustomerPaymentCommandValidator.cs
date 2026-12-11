using FluentValidation;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers.Commands.RecordCustomerPayment;

public sealed class RecordCustomerPaymentCommandValidator : AbstractValidator<RecordCustomerPaymentCommand>
{
    public RecordCustomerPaymentCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage(CustomerErrors.PaymentAmountInvalid);
        RuleFor(x => x.Reference).MaximumLength(CustomerLedgerEntry.TextMaxLength).WithMessage(CustomerErrors.TextTooLong);
        RuleFor(x => x.Note).MaximumLength(CustomerLedgerEntry.TextMaxLength).WithMessage(CustomerErrors.TextTooLong);
    }
}
