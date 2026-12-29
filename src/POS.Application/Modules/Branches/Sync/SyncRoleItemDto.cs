namespace POS.Application.Modules.Branches.Sync;

public sealed record SyncRoleItemDto(string Name, IReadOnlyList<string> Permissions);
