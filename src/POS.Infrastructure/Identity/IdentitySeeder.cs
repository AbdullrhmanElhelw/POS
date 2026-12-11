using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using POS.Domain.Identity;

namespace POS.Infrastructure.Identity;

/// <summary>Creates the default roles with their permissions and the first administrator. Safe to run repeatedly.</summary>
public sealed class IdentitySeeder(UserManager<ApplicationUser> users, RoleManager<ApplicationRole> roles)
{
    public async Task SeedAsync(string adminUserName, string? adminPassword)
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

        // Roles are safe to initialize automatically; provisioning a privileged account requires an
        // operator-supplied secret so a fresh deployment never inherits a known default password.
        if (!string.IsNullOrWhiteSpace(adminPassword) && await users.FindByNameAsync(adminUserName) is null)
        {
            var admin = new ApplicationUser { UserName = adminUserName, FullName = adminUserName, IsActive = true };
            Ensure(await users.CreateAsync(admin, adminPassword));
            Ensure(await users.AddToRoleAsync(admin, RoleNames.Admin));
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
