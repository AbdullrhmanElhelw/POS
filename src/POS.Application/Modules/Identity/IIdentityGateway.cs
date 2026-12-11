using POS.Application.Common.Paging;
using POS.Application.Common.Results;
using POS.Application.Modules.Identity.Roles;
using POS.Application.Modules.Identity.Users;
using POS.Application.Modules.Identity.Users.Queries.SearchUsers;
using POS.Domain.Identity;

namespace POS.Application.Modules.Identity;

/// <summary>Persistence contract for users and roles, implemented by Infrastructure on top of ASP.NET Core Identity.</summary>
public interface IIdentityGateway
{
    Task<PagedResult<UserDto>> SearchUsersAsync(SearchUsersQuery query, CancellationToken cancellationToken);

    Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken);

    Task<Result<Guid>> CreateUserAsync(UserProfile profile, string password, CancellationToken cancellationToken);

    Task<Result> UpdateUserAsync(Guid id, UserProfile profile, bool isActive, CancellationToken cancellationToken);

    Task<Result> ResetPasswordAsync(Guid id, string newPassword, CancellationToken cancellationToken);

    Task<Result> ChangePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken cancellationToken);

    Task<Result> CreateRoleAsync(RolePermissionSet permissions, CancellationToken cancellationToken);

    Task<Result> DeleteRoleAsync(string roleName, CancellationToken cancellationToken);

    Task<Result> SetRolePermissionsAsync(RolePermissionSet permissions, CancellationToken cancellationToken);
}
