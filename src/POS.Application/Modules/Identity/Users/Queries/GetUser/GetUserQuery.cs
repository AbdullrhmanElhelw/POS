using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Queries.GetUser;

public sealed record GetUserQuery(Guid UserId) : IQuery<UserDto>, IRequirePermission
{
    public string Permission => Permissions.UsersManage;
}
