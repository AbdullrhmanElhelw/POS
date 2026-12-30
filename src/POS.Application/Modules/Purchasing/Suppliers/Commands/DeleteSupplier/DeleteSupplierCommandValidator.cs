using FluentValidation;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.DeleteSupplier;

public sealed class DeleteSupplierCommandValidator : AbstractValidator<DeleteSupplierCommand>
{
    public DeleteSupplierCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
