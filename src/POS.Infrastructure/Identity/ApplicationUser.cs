using Microsoft.AspNetCore.Identity;

namespace POS.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    /// <summary>When the user last signed in successfully, or null if never.</summary>
    public DateTime? LastLoginAtUtc { get; set; }

    /// <summary>Optional branch assignment in HQ mode. Null means unassigned / HQ global staff.</summary>
    public int? BranchId { get; set; }
}
