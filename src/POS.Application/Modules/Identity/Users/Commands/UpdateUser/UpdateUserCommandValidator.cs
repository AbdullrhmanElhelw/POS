using FluentValidation;

namespace POS.Application.Modules.Identity.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator() => Include(new UserFieldsValidator<UpdateUserCommand>());
}
