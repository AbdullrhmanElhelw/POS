using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.CreateUser;

public sealed record CreateUserCommand : ICommand<Guid>, IUserFields, IRequirePermission
{
    public string UserName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public int? BranchId { get; init; }

    string IRequirePermission.Permission => Permissions.UsersManage;
}
