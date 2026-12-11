using FluentValidation;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.CreateUser;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        Include(new UserFieldsValidator<CreateUserCommand>());
        RuleFor(x => x.Password).NotEmpty().WithMessage(IdentityErrors.PasswordRequired);
    }
}
