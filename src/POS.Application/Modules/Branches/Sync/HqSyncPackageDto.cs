using POS.Domain.Catalog;

namespace POS.Application.Modules.Branches.Sync;

public sealed record HqSyncPackageDto(
    string BranchCode,
    string BranchName,
    PriceTier PriceTier,
    DateTime GeneratedAtUtc,
    IReadOnlyList<SyncUnitItemDto> Units,
    IReadOnlyList<SyncBrandItemDto> Brands,
    IReadOnlyList<SyncCategoryItemDto> Categories,
    IReadOnlyList<SyncProductItemDto> Products,
    IReadOnlyList<SyncRoleItemDto> Roles,
    IReadOnlyList<SyncUserItemDto> Users);
