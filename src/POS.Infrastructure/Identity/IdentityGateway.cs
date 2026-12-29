using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Common.Results;
using POS.Application.Modules.Identity;
using POS.Application.Modules.Identity.Roles;
using POS.Application.Modules.Identity.Users;
using POS.Application.Modules.Identity.Users.Queries.SearchUsers;
using POS.Domain.Identity;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Identity;

public sealed class IdentityGateway(
    PosDbContext db,
    UserManager<ApplicationUser> users,
    RoleManager<ApplicationRole> roles) : IIdentityGateway
{
    public async Task<PagedResult<UserDto>> SearchUsersAsync(SearchUsersQuery query, CancellationToken cancellationToken)
    {
        var source = db.Users.AsNoTracking();

        if (!query.IncludeInactive)
        {
            source = source.Where(u => u.IsActive);
        }

        if (query.Term is { } term)
        {
            source = source.Where(u => u.UserName!.Contains(term) || u.FullName.Contains(term));
        }

        var totalCount = await source.CountAsync(cancellationToken);

        var items = await ProjectToDto(source.OrderBy(u => u.UserName))
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<UserDto>(items, totalCount, query.Page, query.PageSize);
    }

    public Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken) =>
        ProjectToDto(db.Users.AsNoTracking().Where(u => u.Id == id)).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken)
    {
        var all = await db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync(cancellationToken);
        var claims = await db.RoleClaims.AsNoTracking()
            .Where(c => c.ClaimType == PermissionClaim.Type)
            .ToListAsync(cancellationToken);

        return all
            .Select(r => new RoleDto(
                r.Name!,
                claims.Where(c => c.RoleId == r.Id).Select(c => c.ClaimValue!).Order().ToList()))
            .ToList();
    }

    public async Task<Result<Guid>> CreateUserAsync(UserProfile input, string password, CancellationToken cancellationToken)
    {
        if (await roles.FindByNameAsync(input.RoleName) is null)
        {
            return Result<Guid>.Failure(IdentityErrors.RoleNotFound);
        }

        var user = new ApplicationUser { UserName = input.UserName, FullName = input.FullName, IsActive = true, BranchId = input.BranchId };
        var created = await users.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            return Result<Guid>.Failure(Map(created));
        }

        var assigned = await users.AddToRoleAsync(user, input.RoleName);
        if (!assigned.Succeeded)
        {
            // Do not leave a user without a role behind.
            await users.DeleteAsync(user);
            return Result<Guid>.Failure(Map(assigned));
        }

        return Result<Guid>.Success(user.Id);
    }

    public async Task<Result> UpdateUserAsync(Guid id, UserProfile input, bool isActive, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        if (await roles.FindByNameAsync(input.RoleName) is null)
        {
            return Result.Failure(IdentityErrors.RoleNotFound);
        }

        user.FullName = input.FullName;
        user.IsActive = isActive;
        user.BranchId = input.BranchId;
        var updated = await users.UpdateAsync(user);
        if (!updated.Succeeded)
        {
            return Result.Failure(Map(updated));
        }

        var current = await users.GetRolesAsync(user);
        if (!current.Contains(input.RoleName) || current.Count != 1)
        {
            var removed = await users.RemoveFromRolesAsync(user, current);
            var added = removed.Succeeded ? await users.AddToRoleAsync(user, input.RoleName) : removed;
            if (!added.Succeeded)
            {
                return Result.Failure(Map(added));
            }
        }

        // Invalidates existing sign-in cookies; the host re-validates the stamp on each request.
        await users.UpdateSecurityStampAsync(user);
        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(Guid id, string newPassword, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        var token = await users.GeneratePasswordResetTokenAsync(user);
        var reset = await users.ResetPasswordAsync(user, token, newPassword);
        return reset.Succeeded ? Result.Success() : Result.Failure(Map(reset));
    }

    public async Task<Result> ChangePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id.ToString());
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        var changed = await users.ChangePasswordAsync(user, currentPassword, newPassword);
        if (changed.Succeeded)
        {
            return Result.Success();
        }

        return changed.Errors.Any(e => e.Code == "PasswordMismatch")
            ? Result.Failure(IdentityErrors.CurrentPasswordWrong)
            : Result.Failure(Map(changed));
    }

    public async Task<Result> CreateRoleAsync(RolePermissionSet set, CancellationToken cancellationToken)
    {
        if (await roles.FindByNameAsync(set.RoleName) is not null)
        {
            return Result.Failure(IdentityErrors.RoleNameDuplicate);
        }

        var created = await roles.CreateAsync(new ApplicationRole(set.RoleName));
        if (!created.Succeeded)
        {
            return Result.Failure(CommonErrors.Unexpected);
        }

        return await SetRolePermissionsAsync(set, cancellationToken);
    }

    public async Task<Result> DeleteRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        if (new[] { RoleNames.Admin, RoleNames.Manager, RoleNames.Cashier }
            .Contains(roleName, StringComparer.OrdinalIgnoreCase))
        {
            return Result.Failure(IdentityErrors.RoleBuiltIn);
        }

        var role = await roles.FindByNameAsync(roleName);
        if (role is null)
        {
            return Result.Failure(IdentityErrors.RoleNotFound);
        }

        if ((await users.GetUsersInRoleAsync(roleName)).Count > 0)
        {
            return Result.Failure(IdentityErrors.RoleInUse);
        }

        var deleted = await roles.DeleteAsync(role);
        return deleted.Succeeded ? Result.Success() : Result.Failure(CommonErrors.Unexpected);
    }

    public async Task<Result> SetRolePermissionsAsync(RolePermissionSet set, CancellationToken cancellationToken)
    {
        var roleName = set.RoleName;
        var permissions = set.Permissions;
        var role = await roles.FindByNameAsync(roleName);
        if (role is null)
        {
            return Result.Failure(IdentityErrors.RoleNotFound);
        }

        var existing = (await roles.GetClaimsAsync(role)).Where(c => c.Type == PermissionClaim.Type).ToList();

        foreach (var claim in existing.Where(c => !permissions.Contains(c.Value)))
        {
            await EnsureAsync(roles.RemoveClaimAsync(role, claim));
        }

        foreach (var permission in permissions.Where(p => existing.All(c => c.Value != p)))
        {
            await EnsureAsync(roles.AddClaimAsync(role, new Claim(PermissionClaim.Type, permission)));
        }

        // Permissions are copied into the sign-in cookie, so affected users must sign in again to get the new set.
        foreach (var user in await users.GetUsersInRoleAsync(roleName))
        {
            await users.UpdateSecurityStampAsync(user);
        }

        return Result.Success();
    }

    private IQueryable<UserDto> ProjectToDto(IQueryable<ApplicationUser> source) =>
        from u in source
        let roleName = (from ur in db.UserRoles
                        join r in db.Roles on ur.RoleId equals r.Id
                        where ur.UserId == u.Id
                        select r.Name).FirstOrDefault()
        let branchName = (from b in db.Branches
                          where u.BranchId != null && b.Id == u.BranchId
                          select b.Name).FirstOrDefault()
        select new UserDto(u.Id, u.UserName!, u.FullName, roleName, u.IsActive, u.LastLoginAtUtc, u.BranchId, branchName);

    private static string[] Map(IdentityResult result) =>
        result.Errors.Select(e => e.Code switch
        {
            "DuplicateUserName" => IdentityErrors.UserNameDuplicate,
            "InvalidUserName" => IdentityErrors.UserNameInvalid,
            var code when code.StartsWith("Password", StringComparison.Ordinal) => IdentityErrors.PasswordWeak,
            _ => CommonErrors.Unexpected,
        }).Distinct().ToArray();

    private static async Task EnsureAsync(Task<IdentityResult> operation)
    {
        var result = await operation;
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
