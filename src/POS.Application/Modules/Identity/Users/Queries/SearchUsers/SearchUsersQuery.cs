using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity.Users.Queries.SearchUsers;

public sealed record SearchUsersQuery : IQuery<PagedResult<UserDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public bool IncludeInactive { get; init; } = true;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.UsersManage;
}
