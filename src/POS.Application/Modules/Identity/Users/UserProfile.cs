namespace POS.Application.Modules.Identity.Users;

/// <summary>The normalized, validated profile of a user that the gateway stores.</summary>
public sealed record UserProfile(string UserName, string FullName, string RoleName, int? BranchId = null);
