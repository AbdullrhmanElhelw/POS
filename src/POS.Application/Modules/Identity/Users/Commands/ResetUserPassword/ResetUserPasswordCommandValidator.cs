using FluentValidation;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.ResetUserPassword;

public sealed class ResetUserPasswordCommandValidator : AbstractValidator<ResetUserPasswordCommand>
{
    public ResetUserPasswordCommandValidator() =>
        RuleFor(x => x.NewPassword).NotEmpty().WithMessage(IdentityErrors.PasswordRequired);
}
