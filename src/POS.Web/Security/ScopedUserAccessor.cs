using System.Security.Claims;

namespace POS.Web.Security;

/// <summary>
/// Carries the signed-in principal into a component-owned DI scope.
/// A scope created by OwningComponentBase does not share the circuit's authentication state.
/// </summary>
public sealed class ScopedUserAccessor
{
    public ClaimsPrincipal User { get; set; } = new(new ClaimsIdentity());
}
