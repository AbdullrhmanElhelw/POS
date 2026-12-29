using POS.Application.Common.Results;
using POS.Application.Modules.Branches.Sync;
using POS.Domain.Catalog;
using POS.Domain.Settings;

namespace POS.Application.Modules.Branches;

public interface IBranchesSyncService
{
    Task<IReadOnlyList<BranchDto>> GetBranchesAsync(CancellationToken ct = default);

    Task<Result<int>> SaveBranchAsync(int? id, string name, string code, PriceTier priceTier, bool isActive, CancellationToken ct = default);

    Task<Result> DeleteBranchAsync(int id, CancellationToken ct = default);

    Task<Result<string>> RegenerateSyncKeyAsync(int id, CancellationToken ct = default);

    Task<Result> UpdateHqSyncConfigAsync(SystemNodeRole role, string? hqUrl, string? branchCode, string? branchSyncKey, CancellationToken ct = default);

    Task<Result<HqSyncPackageDto>> BuildHqPackageAsync(string branchCode, string syncKey, CancellationToken ct = default);

    Task<Result<BranchPullSummaryDto>> ApplyPackageAsync(HqSyncPackageDto package, CancellationToken ct = default);

    Task<Result<BranchPullSummaryDto>> PullFromHqAsync(CancellationToken ct = default);
}
