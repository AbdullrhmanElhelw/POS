using FluentValidation;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.ChangeMyPassword;

public sealed class ChangeMyPasswordCommandValidator : AbstractValidator<ChangeMyPasswordCommand>
{
    public ChangeMyPasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage(IdentityErrors.CurrentPasswordRequired);
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage(IdentityErrors.PasswordRequired);
    }
}
