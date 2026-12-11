using POS.Application.Common.Messaging;

namespace POS.Application.Modules.Identity.Roles.Commands.DeleteRole;

public sealed record DeleteRoleCommand(string RoleName) : ICommand, IRequirePermission
{
    string IRequirePermission.Permission => POS.Domain.Identity.Permissions.UsersManage;
}
