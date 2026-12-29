namespace POS.Application.Modules.Identity.Users;

public sealed record UserDto(
    Guid Id,
    string UserName,
    string FullName,
    string? RoleName,
    bool IsActive,
    DateTime? LastLoginAtUtc = null,
    int? BranchId = null,
    string? BranchName = null);
