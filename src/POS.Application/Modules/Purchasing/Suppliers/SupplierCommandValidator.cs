using FluentValidation;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers;

public abstract class SupplierCommandValidator<T> : AbstractValidator<T> where T : ISupplierFields
{
    protected SupplierCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(PurchasingErrors.SupplierNameRequired)
            .MaximumLength(Supplier.NameMaxLength).WithMessage(PurchasingErrors.SupplierNameTooLong);

        RuleFor(x => x.Phone).MaximumLength(Supplier.ContactMaxLength).WithMessage(PurchasingErrors.SupplierContactTooLong);
        RuleFor(x => x.Email).MaximumLength(Supplier.ContactMaxLength).WithMessage(PurchasingErrors.SupplierContactTooLong);
        RuleFor(x => x.Address).MaximumLength(Supplier.ContactMaxLength).WithMessage(PurchasingErrors.SupplierContactTooLong);
        RuleFor(x => x.TaxNumber).MaximumLength(Supplier.ContactMaxLength).WithMessage(PurchasingErrors.SupplierContactTooLong);
    }
}
