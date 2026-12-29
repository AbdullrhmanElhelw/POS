using POS.Domain.Catalog;

namespace POS.Application.Modules.Branches;

public sealed record BranchDto(
    int Id,
    string Name,
    string Code,
    PriceTier PriceTier,
    string SyncKey,
    bool IsActive,
    DateTime? LastSyncedAtUtc,
    int AssignedUserCount);
