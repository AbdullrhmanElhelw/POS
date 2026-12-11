using System.Security.Claims;
using POS.Application.Common.Abstractions;
using POS.Infrastructure.Identity;

namespace POS.Web.Security;

public sealed class CurrentUser(ScopedUserAccessor accessor) : ICurrentUser
{
    public bool IsAuthenticated => accessor.User.Identity?.IsAuthenticated == true;

    public Guid? UserId =>
        Guid.TryParse(accessor.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string? UserName => accessor.User.FindFirstValue(ClaimTypes.Name);

    public bool HasPermission(string permission) =>
        IsAuthenticated && accessor.User.HasClaim(PermissionClaim.Type, permission);
}
