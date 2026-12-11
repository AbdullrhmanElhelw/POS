using POS.Domain.Common;

namespace POS.Domain.Identity;

public static class UserDeactivationPolicy
{
    /// <summary>A user may not deactivate their own account, or nobody could undo it.</summary>
    public static void EnsureAllowed(Guid? actorId, Guid targetId, bool targetStaysActive)
    {
        if (!targetStaysActive && actorId == targetId)
        {
            throw new DomainException(IdentityErrors.CannotDeactivateSelf);
        }
    }
}
