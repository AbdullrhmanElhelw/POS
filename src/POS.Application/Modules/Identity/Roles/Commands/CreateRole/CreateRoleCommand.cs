using POS.Application.Common.Messaging;

namespace POS.Application.Modules.Identity.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(string RoleName, IReadOnlyCollection<string> Permissions)
    : ICommand, IRequirePermission
{
    string IRequirePermission.Permission => POS.Domain.Identity.Permissions.UsersManage;
}
