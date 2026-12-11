using FluentValidation;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users;

public interface IUserFields
{
    string UserName { get; }

    string FullName { get; }

    string RoleName { get; }
}
