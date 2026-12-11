using POS.Domain.Common;

namespace POS.Domain.Identity;

/// <summary>The permissions granted to one role. Only a valid set can be created.</summary>
public sealed class RolePermissionSet
{
    private RolePermissionSet(string roleName, IReadOnlyList<string> permissions)
    {
        RoleName = roleName;
        Permissions = permissions;
    }

    public const int NameMaxLength = 50;

    public string RoleName { get; }

    public IReadOnlyList<string> Permissions { get; }

    public static RolePermissionSet Create(string roleName, IEnumerable<string> permissions)
    {
        var name = roleName?.Trim() ?? string.Empty;
        if (name.Length == 0)
        {
            throw new DomainException(IdentityErrors.RoleNameRequired);
        }

        if (name.Length > NameMaxLength)
        {
            throw new DomainException(IdentityErrors.RoleNameTooLong);
        }

        roleName = name;
        var distinct = permissions.Distinct().Order().ToList();

        if (distinct.Any(p => !Identity.Permissions.All.Contains(p)))
        {
            throw new DomainException(IdentityErrors.PermissionInvalid);
        }

        // Admin is the break-glass role; a subset could leave a deployment without full access.
        if (string.Equals(roleName, RoleNames.Admin, StringComparison.OrdinalIgnoreCase)
            && !Identity.Permissions.All.All(distinct.Contains))
        {
            throw new DomainException(IdentityErrors.AdminMustManageUsers);
        }

        return new RolePermissionSet(roleName, distinct);
    }
}
