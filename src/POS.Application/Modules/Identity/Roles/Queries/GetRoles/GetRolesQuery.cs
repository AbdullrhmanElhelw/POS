using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Roles.Queries.GetRoles;

public sealed record GetRolesQuery : IQuery<IReadOnlyList<RoleDto>>, IRequirePermission
{
    public string Permission => Permissions.UsersManage;
}
