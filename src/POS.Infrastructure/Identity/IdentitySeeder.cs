using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using POS.Domain.Identity;

namespace POS.Infrastructure.Identity;

/// <summary>Creates default roles and provisions an administrator from explicitly supplied configuration.</summary>
public sealed class IdentitySeeder(UserManager<ApplicationUser> users, RoleManager<ApplicationRole> roles)
{
    public async Task SeedAsync(string adminUserName, string? adminPassword, bool resetExistingAdminPassword = false)
    {
        foreach (var (roleName, permissions) in DefaultRolePermissions.Map)
        {
            var role = await roles.FindByNameAsync(roleName);
            if (role is null)
            {
                role = new ApplicationRole(roleName);
                Ensure(await roles.CreateAsync(role));
            }

            var existing = (await roles.GetClaimsAsync(role))
                .Where(c => c.Type == PermissionClaim.Type)
                .Select(c => c.Value)
                .ToHashSet();

            foreach (var permission in permissions.Where(p => !existing.Contains(p)))
            {
                Ensure(await roles.AddClaimAsync(role, new Claim(PermissionClaim.Type, permission)));
            }
        }

        if (resetExistingAdminPassword && string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException("Seed:AdminPassword must be configured when Seed:ResetExistingAdminPassword is enabled.");
        }

        // A configured initial password provisions a missing account; existing users are changed
        // only with the explicit reset switch.
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        var adminUser = await users.FindByNameAsync(adminUserName);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser { UserName = adminUserName, FullName = adminUserName, IsActive = true };
            Ensure(await users.CreateAsync(adminUser, adminPassword));
            Ensure(await users.AddToRoleAsync(adminUser, RoleNames.Admin));
            return;
        }

        if (resetExistingAdminPassword)
        {
            var resetToken = await users.GeneratePasswordResetTokenAsync(adminUser);
            Ensure(await users.ResetPasswordAsync(adminUser, resetToken, adminPassword));
            if (adminUser.LockoutEnabled)
            {
                Ensure(await users.SetLockoutEndDateAsync(adminUser, null));
                Ensure(await users.ResetAccessFailedCountAsync(adminUser));
            }
        }
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Identity seeding failed: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
