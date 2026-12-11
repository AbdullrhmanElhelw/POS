using POS.Domain.Common;

namespace POS.Domain.Identity;

/// <summary>Prevents the currently signed-in administrator from removing their own recovery access.</summary>
public static class AdminRoleChangePolicy
{
    public static void EnsureAllowed(Guid? actorId, Guid targetId, string? currentRole, string nextRole)
    {
        if (actorId == targetId
            && string.Equals(currentRole, RoleNames.Admin, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(nextRole, RoleNames.Admin, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException(IdentityErrors.CannotDemoteSelf);
        }
    }
}
