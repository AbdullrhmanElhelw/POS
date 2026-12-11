using FluentValidation;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Registers;

/// <summary>Name rules shared by create and update; the name must also be unique.</summary>
public abstract class RegisterCommandValidator<T> : AbstractValidator<T> where T : IRegisterFields
{
    protected RegisterCommandValidator(ICashRepository repository)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CashErrors.RegisterNameRequired)
            .MaximumLength(CashRegister.NameMaxLength).WithMessage(CashErrors.RegisterNameTooLong);

        RuleFor(x => x)
            .MustAsync(async (x, token) => !await repository.RegisterNameExistsAsync(x.Name.Trim(), x.ExcludedRegisterId, token))
            .When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage(CashErrors.RegisterNameDuplicate);
    }
}
