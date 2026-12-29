using POS.Domain.Catalog;

namespace POS.Application.Modules.Branches.Sync;

public sealed record BranchPullSummaryDto(
    string BranchName,
    PriceTier AppliedPriceTier,
    int CategoriesSynced,
    int ProductsSynced,
    int RolesSynced,
    int UsersSynced,
    DateTime SyncedAtUtc);
