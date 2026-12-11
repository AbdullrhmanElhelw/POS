using FluentValidation;
using POS.Domain.Customers;

namespace POS.Application.Modules.Customers.Customers;

public abstract class CustomerCommandValidator<T> : AbstractValidator<T> where T : ICustomerFields
{
    protected CustomerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CustomerErrors.NameRequired)
            .MaximumLength(Customer.NameMaxLength).WithMessage(CustomerErrors.NameTooLong);

        RuleFor(x => x.Phone).MaximumLength(Customer.TextMaxLength).WithMessage(CustomerErrors.TextTooLong);
        RuleFor(x => x.Email).MaximumLength(Customer.TextMaxLength).WithMessage(CustomerErrors.TextTooLong);
        RuleFor(x => x.Address).MaximumLength(Customer.TextMaxLength).WithMessage(CustomerErrors.TextTooLong);
        RuleFor(x => x.Group).MaximumLength(Customer.TextMaxLength).WithMessage(CustomerErrors.TextTooLong);
        RuleFor(x => x.Notes).MaximumLength(Customer.NotesMaxLength).WithMessage(CustomerErrors.TextTooLong);
        RuleFor(x => x.CreditLimit).GreaterThanOrEqualTo(0).WithMessage(CustomerErrors.CreditLimitInvalid);
    }
}
