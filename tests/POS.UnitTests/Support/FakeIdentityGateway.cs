using POS.Application.Common.Paging;
using POS.Application.Common.Results;
using POS.Application.Modules.Identity;
using POS.Application.Modules.Identity.Roles;
using POS.Application.Modules.Identity.Users;
using POS.Application.Modules.Identity.Users.Queries.SearchUsers;
using POS.Domain.Identity;

namespace POS.UnitTests.Support;

public sealed class FakeIdentityGateway : IIdentityGateway
{
    public List<UserProfile> Created { get; } = [];

    public List<(string Role, string[] Permissions)> PermissionChanges { get; } = [];

    public Task<PagedResult<UserDto>> SearchUsersAsync(SearchUsersQuery query, CancellationToken cancellationToken) =>
        Task.FromResult(new PagedResult<UserDto>([new UserDto(Guid.NewGuid(), "admin", "Admin", RoleNames.Admin, true)], 1, query.Page, query.PageSize));

    public Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult<UserDto?>(new UserDto(id, "admin", "Admin", RoleNames.Admin, true));

    public Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<RoleDto>>([new RoleDto(RoleNames.Admin, Permissions.All)]);

    public Task<Result<Guid>> CreateUserAsync(UserProfile input, string password, CancellationToken cancellationToken)
    {
        Created.Add(input);
        return Task.FromResult(Result<Guid>.Success(Guid.NewGuid()));
    }

    public Task<Result> UpdateUserAsync(Guid id, UserProfile input, bool isActive, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> ResetPasswordAsync(Guid id, string newPassword, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> ChangePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());

    public Task<Result> CreateRoleAsync(RolePermissionSet permissions, CancellationToken cancellationToken) => Task.FromResult(Result.Success());

    public Task<Result> DeleteRoleAsync(string roleName, CancellationToken cancellationToken) => Task.FromResult(Result.Success());

    public Task<Result> SetRolePermissionsAsync(RolePermissionSet set, CancellationToken cancellationToken)
    {
        PermissionChanges.Add((set.RoleName, set.Permissions.ToArray()));
        return Task.FromResult(Result.Success());
    }
}
