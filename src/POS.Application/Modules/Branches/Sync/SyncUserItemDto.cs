namespace POS.Application.Modules.Branches.Sync;

public sealed record SyncUserItemDto(
    string UserName,
    string FullName,
    string? PasswordHash,
    string? RoleName,
    bool IsActive);
