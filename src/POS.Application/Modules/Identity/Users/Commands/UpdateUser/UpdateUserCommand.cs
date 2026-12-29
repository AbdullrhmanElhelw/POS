using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand : ICommand, IUserFields, IRequirePermission
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;
    public bool IsActive { get; init; } = true;
    public int? BranchId { get; init; }

    string IRequirePermission.Permission => Permissions.UsersManage;
}
