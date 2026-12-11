namespace POS.Infrastructure.Identity;

public static class PermissionClaim
{
    /// <summary>Claim type used on roles (and therefore on the signed-in principal) for each granted permission.</summary>
    public const string Type = "permission";
}
