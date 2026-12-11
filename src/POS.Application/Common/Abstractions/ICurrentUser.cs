namespace POS.Application.Common.Abstractions;

/// <summary>The signed-in user of the current operation. Implemented by the host application.</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    Guid? UserId { get; }

    string? UserName { get; }

    bool HasPermission(string permission);
}
