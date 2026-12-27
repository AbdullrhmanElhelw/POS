using FluentValidation;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users;

public sealed class UserFieldsValidator<T> : AbstractValidator<T> where T : IUserFields
{
    public const int UserNameMaxLength = 50;
    public const int FullNameMaxLength = 100;

    public UserFieldsValidator()
    {
        RuleFor(x => x.UserName.Trim())
            .NotEmpty().WithMessage(IdentityErrors.UserNameRequired)
            .MaximumLength(UserNameMaxLength).WithMessage(IdentityErrors.UserNameTooLong)
            .Matches(@"^[\p{L}\p{N}._-]+$").WithMessage(IdentityErrors.UserNameInvalid);

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage(IdentityErrors.FullNameRequired)
            .MaximumLength(FullNameMaxLength).WithMessage(IdentityErrors.FullNameTooLong);

        RuleFor(x => x.RoleName).NotEmpty().WithMessage(IdentityErrors.RoleRequired);
    }
}
