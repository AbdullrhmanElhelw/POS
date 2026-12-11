using POS.Application.Common.Abstractions;

namespace POS.UnitTests.Support;

public sealed class FakeCurrentUser(params string[] permissions) : ICurrentUser
{
    public IReadOnlyCollection<string> Permissions { get; set; } = permissions;

    public Guid? UserId { get; set; }

    public string? UserName { get; set; } = "tester";

    public bool IsAuthenticated => true;

    public bool HasPermission(string permission) => Permissions.Contains(permission);
}
