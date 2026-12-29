using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using POS.Application.Common.Results;
using POS.Application.Modules.Branches;
using POS.Application.Modules.Branches.Sync;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Settings;
using POS.Domain.Branches;
using POS.Domain.Catalog;
using POS.Domain.Common;
using POS.Domain.Settings;
using POS.Infrastructure.Identity;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Branches;

public sealed class BranchesSyncService(
    PosDbContext db,
    BusinessSettingsProvider settingsProvider,
    IMemoryCache cache,
    HttpClient? httpClient = null) : IBranchesSyncService
{
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(45) };

    public async Task<IReadOnlyList<BranchDto>> GetBranchesAsync(CancellationToken ct = default)
    {
        var userCounts = await db.Users.AsNoTracking()
            .Where(u => u.BranchId != null)
            .GroupBy(u => u.BranchId!.Value)
            .Select(g => new { BranchId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.BranchId, x => x.Count, ct);

        var branches = await db.Branches.AsNoTracking()
            .OrderBy(b => b.Code)
            .ToListAsync(ct);

        return branches
            .Select(b => new BranchDto(
                b.Id,
                b.Name,
                b.Code,
                b.PriceTier,
                b.SyncKey,
                b.IsActive,
                b.LastSyncedAtUtc,
                userCounts.GetValueOrDefault(b.Id)))
            .ToList();
    }

    public async Task<Result<int>> SaveBranchAsync(int? id, string name, string code, PriceTier priceTier, bool isActive, CancellationToken ct = default)
    {
        var normalizedCode = (code ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCode))
        {
            return Result<int>.Failure(BranchErrors.CodeRequired);
        }

        var duplicate = await db.Branches.AnyAsync(b => b.Code == normalizedCode && b.Id != id, ct);
        if (duplicate)
        {
            return Result<int>.Failure(BranchErrors.CodeDuplicate);
        }

        if (id is { } branchId)
        {
            var existing = await db.Branches.FirstOrDefaultAsync(b => b.Id == branchId, ct);
            if (existing is null)
            {
                return Result<int>.Failure(BranchErrors.NotFound);
            }

            existing.Update(name, normalizedCode, priceTier, isActive);
            await db.SaveChangesAsync(ct);
            return Result<int>.Success(existing.Id);
        }

        var created = Branch.Create(name, normalizedCode, priceTier, isActive);
        db.Branches.Add(created);
        await db.SaveChangesAsync(ct);
        return Result<int>.Success(created.Id);
    }

    public async Task<Result> DeleteBranchAsync(int id, CancellationToken ct = default)
    {
        var branch = await db.Branches.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (branch is null)
        {
            return Result.Failure(BranchErrors.NotFound);
        }

        var assignedUsers = await db.Users.Where(u => u.BranchId == id).ToListAsync(ct);
        foreach (var user in assignedUsers)
        {
            user.BranchId = null;
        }

        db.Branches.Remove(branch);
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<string>> RegenerateSyncKeyAsync(int id, CancellationToken ct = default)
    {
        var branch = await db.Branches.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (branch is null)
        {
            return Result<string>.Failure(BranchErrors.NotFound);
        }

        branch.RegenerateSyncKey();
        await db.SaveChangesAsync(ct);
        return Result<string>.Success(branch.SyncKey);
    }

    public async Task<Result> UpdateHqSyncConfigAsync(SystemNodeRole role, string? hqUrl, string? branchCode, string? branchSyncKey, CancellationToken ct = default)
    {
        var settings = await EnsureSettingsAsync(ct);
        settings.UpdateHqSyncConfig(role, hqUrl, branchCode, branchSyncKey);
        await db.SaveChangesAsync(ct);
        settingsProvider.Invalidate();
        return Result.Success();
    }

    public async Task<Result<HqSyncPackageDto>> BuildHqPackageAsync(string branchCode, string syncKey, CancellationToken ct = default)
    {
        var settings = await db.BusinessSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        if (settings is not { NodeRole: SystemNodeRole.Headquarters })
        {
            return Result<HqSyncPackageDto>.Failure(BranchErrors.SyncNotHq);
        }

        var normalizedCode = (branchCode ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCode) || string.IsNullOrWhiteSpace(syncKey))
        {
            return Result<HqSyncPackageDto>.Failure(BranchErrors.SyncUnauthorized);
        }

        var branch = await db.Branches.FirstOrDefaultAsync(b => b.Code == normalizedCode && b.IsActive, ct);
        if (branch is null || !FixedEquals(branch.SyncKey, syncKey.Trim()))
        {
            return Result<HqSyncPackageDto>.Failure(BranchErrors.SyncUnauthorized);
        }

        var now = DateTime.UtcNow;
        branch.MarkSynced(now);
        await db.SaveChangesAsync(ct);

        var units = await db.Units.AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new SyncUnitItemDto(u.Name, u.Symbol))
            .ToListAsync(ct);

        var brands = await db.Brands.AsNoTracking()
            .OrderBy(b => b.Id)
            .Select(b => new SyncBrandItemDto(b.Name))
            .ToListAsync(ct);

        var rawCategories = await db.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);
        var categoryNameById = rawCategories.ToDictionary(c => c.Id, c => c.Name);
        var categories = rawCategories
            .OrderBy(c => c.ParentCategoryId.HasValue ? 1 : 0)
            .ThenBy(c => c.Id)
            .Select(c => new SyncCategoryItemDto(
                c.Name,
                c.ParentCategoryId is { } pid && categoryNameById.TryGetValue(pid, out var pName) ? pName : null))
            .ToList();

        var unitNameById = await db.Units.AsNoTracking().ToDictionaryAsync(u => u.Id, u => u.Name, ct);
        var brandNameById = await db.Brands.AsNoTracking().ToDictionaryAsync(b => b.Id, b => b.Name, ct);

        var rawProducts = await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);
        var products = rawProducts
            .Where(p => categoryNameById.ContainsKey(p.CategoryId) && unitNameById.ContainsKey(p.UnitId))
            .Select(p => new SyncProductItemDto(
                p.Name,
                p.Sku,
                p.Barcode,
                p.ExtraBarcodes,
                p.Description,
                categoryNameById[p.CategoryId],
                p.BrandId is { } bid && brandNameById.TryGetValue(bid, out var bName) ? bName : null,
                unitNameById[p.UnitId],
                p.PurchaseCost.Amount,
                p.SellingPrice.Amount,
                p.SellingPrice2,
                p.SellingPrice3,
                p.SellingPrice4,
                p.MinimumStock.Value,
                p.TaxRatePercent,
                p.DiscountAllowed,
                p.PackName,
                p.PackSize,
                p.Type,
                p.IsActive))
            .ToList();

        var allRoles = await db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync(ct);
        var allRoleClaims = await db.RoleClaims.AsNoTracking()
            .Where(c => c.ClaimType == PermissionClaim.Type)
            .ToListAsync(ct);

        var roles = allRoles
            .Where(r => !string.IsNullOrWhiteSpace(r.Name))
            .Select(r => new SyncRoleItemDto(
                r.Name!,
                allRoleClaims.Where(c => c.RoleId == r.Id && c.ClaimValue != null).Select(c => c.ClaimValue!).Distinct().Order().ToList()))
            .ToList();

        var roleNameById = allRoles.Where(r => r.Name != null).ToDictionary(r => r.Id, r => r.Name!);
        var branchUsers = await db.Users.AsNoTracking()
            .Where(u => u.BranchId == branch.Id && u.UserName != null)
            .OrderBy(u => u.UserName)
            .ToListAsync(ct);

        var branchUserIds = branchUsers.Select(u => u.Id).ToList();
        var userRoles = await db.UserRoles.AsNoTracking()
            .Where(ur => branchUserIds.Contains(ur.UserId))
            .ToListAsync(ct);

        var users = branchUsers
            .Select(u =>
            {
                var ur = userRoles.FirstOrDefault(x => x.UserId == u.Id);
                var rName = ur is not null && roleNameById.TryGetValue(ur.RoleId, out var rn) ? rn : null;
                return new SyncUserItemDto(u.UserName!, u.FullName, u.PasswordHash, rName, u.IsActive);
            })
            .ToList();

        return Result<HqSyncPackageDto>.Success(new HqSyncPackageDto(
            branch.Code,
            branch.Name,
            branch.PriceTier,
            now,
            units,
            brands,
            categories,
            products,
            roles,
            users));
    }

    public async Task<Result<BranchPullSummaryDto>> ApplyPackageAsync(HqSyncPackageDto package, CancellationToken ct = default)
    {
        // 1. Units
        var existingUnits = await db.Units.ToListAsync(ct);
        var unitByName = existingUnits.ToDictionary(u => u.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var u in package.Units)
        {
            if (unitByName.TryGetValue(u.Name.Trim(), out var existing))
            {
                existing.Update(u.Name, u.Symbol);
            }
            else
            {
                var created = Unit.Create(u.Name, u.Symbol);
                db.Units.Add(created);
                unitByName[created.Name] = created;
            }
        }

        // 2. Brands
        var existingBrands = await db.Brands.ToListAsync(ct);
        var brandByName = existingBrands.ToDictionary(b => b.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var b in package.Brands)
        {
            if (!brandByName.ContainsKey(b.Name.Trim()))
            {
                var created = Brand.Create(b.Name);
                db.Brands.Add(created);
                brandByName[created.Name] = created;
            }
        }

        await db.SaveChangesAsync(ct);

        // 3. Categories (two-pass so parent references resolve cleanly)
        var existingCategories = await db.Categories.ToListAsync(ct);
        var catByName = existingCategories.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        foreach (var c in package.Categories)
        {
            if (!catByName.ContainsKey(c.Name.Trim()))
            {
                var created = Category.Create(c.Name);
                db.Categories.Add(created);
                catByName[created.Name] = created;
            }
        }

        await db.SaveChangesAsync(ct);

        foreach (var c in package.Categories)
        {
            if (!catByName.TryGetValue(c.Name.Trim(), out var cat))
            {
                continue;
            }

            int? parentId = !string.IsNullOrWhiteSpace(c.ParentName) && catByName.TryGetValue(c.ParentName.Trim(), out var parent) && parent.Id != cat.Id
                ? parent.Id
                : null;
            cat.SetParent(parentId);
        }

        await db.SaveChangesAsync(ct);

        // 4. Products
        var existingProducts = await db.Products.ToListAsync(ct);
        var bySku = existingProducts
            .Where(p => !string.IsNullOrWhiteSpace(p.Sku))
            .GroupBy(p => p.Sku, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var byBarcode = existingProducts
            .Where(p => !string.IsNullOrWhiteSpace(p.Barcode))
            .GroupBy(p => p.Barcode!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var productsSynced = 0;
        foreach (var item in package.Products)
        {
            if (!catByName.TryGetValue(item.CategoryName.Trim(), out var cat) ||
                !unitByName.TryGetValue(item.UnitName.Trim(), out var unit))
            {
                continue;
            }

            int? brandId = !string.IsNullOrWhiteSpace(item.BrandName) && brandByName.TryGetValue(item.BrandName.Trim(), out var brand)
                ? brand.Id
                : null;

            Product? target = null;
            if (!string.IsNullOrWhiteSpace(item.Sku) && bySku.TryGetValue(item.Sku.Trim(), out var skuMatch))
            {
                target = skuMatch;
            }
            else if (!string.IsNullOrWhiteSpace(item.Barcode) && byBarcode.TryGetValue(item.Barcode.Trim(), out var bcMatch))
            {
                target = bcMatch;
            }
            else
            {
                target = existingProducts.FirstOrDefault(p =>
                    p.CategoryId == cat.Id &&
                    string.Equals(p.Name, item.Name.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            var safeSku = item.Sku?.Trim() ?? string.Empty;
            if (safeSku.Length > 0 && bySku.TryGetValue(safeSku, out var otherSku) && otherSku != target)
            {
                safeSku = string.Empty;
            }

            var safeBarcode = string.IsNullOrWhiteSpace(item.Barcode) ? null : item.Barcode.Trim();
            if (safeBarcode is not null && byBarcode.TryGetValue(safeBarcode, out var otherBc) && otherBc != target)
            {
                safeBarcode = null;
            }

            if (target is null)
            {
                target = Product.Create(
                    item.Name,
                    safeSku,
                    safeBarcode,
                    item.Description,
                    cat.Id,
                    brandId,
                    unit.Id,
                    item.PurchaseCost,
                    item.SellingPrice,
                    item.MinimumStock);
                db.Products.Add(target);
                existingProducts.Add(target);
            }
            else
            {
                target.UpdateDetails(item.Name, safeSku, safeBarcode, item.Description, cat.Id, brandId, unit.Id);
                target.ChangePricing(item.PurchaseCost, item.SellingPrice);
                target.ChangeMinimumStock(item.MinimumStock);
            }

            target.SetTierPrices(item.SellingPrice2, item.SellingPrice3, item.SellingPrice4);
            target.SetTaxAndDiscount(item.TaxRatePercent, item.DiscountAllowed);
            target.SetPack(item.PackName, item.PackSize < 1 ? 1 : item.PackSize);
            target.SetType(item.Type);
            if (!string.IsNullOrWhiteSpace(item.ExtraBarcodes))
            {
                try
                {
                    target.SetExtraBarcodes(item.ExtraBarcodes);
                }
                catch (DomainException)
                {
                    // Skip conflicting extra barcodes locally without aborting the catalog sync.
                }
            }

            if (item.IsActive)
            {
                target.Activate();
            }
            else
            {
                target.Deactivate();
            }

            if (safeSku.Length > 0)
            {
                bySku[safeSku] = target;
            }

            if (safeBarcode is not null)
            {
                byBarcode[safeBarcode] = target;
            }

            productsSynced++;
        }

        await db.SaveChangesAsync(ct);

        // 5. Roles & Permissions
        var existingRoles = await db.Roles.ToListAsync(ct);
        var roleByNorm = existingRoles
            .Where(r => r.NormalizedName != null)
            .ToDictionary(r => r.NormalizedName!, StringComparer.OrdinalIgnoreCase);

        foreach (var r in package.Roles)
        {
            var norm = r.Name.Trim().ToUpperInvariant();
            if (!roleByNorm.TryGetValue(norm, out var role))
            {
                role = new ApplicationRole
                {
                    Id = Guid.NewGuid(),
                    Name = r.Name.Trim(),
                    NormalizedName = norm,
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                };
                db.Roles.Add(role);
                roleByNorm[norm] = role;
            }
        }

        await db.SaveChangesAsync(ct);

        var existingClaims = await db.RoleClaims.Where(c => c.ClaimType == PermissionClaim.Type).ToListAsync(ct);
        foreach (var r in package.Roles)
        {
            var norm = r.Name.Trim().ToUpperInvariant();
            if (!roleByNorm.TryGetValue(norm, out var role))
            {
                continue;
            }

            var currentClaims = existingClaims.Where(c => c.RoleId == role.Id).ToList();
            var wanted = r.Permissions.ToHashSet(StringComparer.Ordinal);

            foreach (var obsolete in currentClaims.Where(c => c.ClaimValue is null || !wanted.Contains(c.ClaimValue)))
            {
                db.RoleClaims.Remove(obsolete);
            }

            foreach (var perm in wanted.Where(p => currentClaims.All(c => c.ClaimValue != p)))
            {
                db.RoleClaims.Add(new IdentityRoleClaim<Guid>
                {
                    RoleId = role.Id,
                    ClaimType = PermissionClaim.Type,
                    ClaimValue = perm,
                });
            }
        }

        await db.SaveChangesAsync(ct);

        // 6. Branch Users
        var existingUsers = await db.Users.ToListAsync(ct);
        var userByNorm = existingUsers
            .Where(u => u.NormalizedUserName != null)
            .ToDictionary(u => u.NormalizedUserName!, StringComparer.OrdinalIgnoreCase);
        var existingUserRoles = await db.UserRoles.ToListAsync(ct);

        var usersSynced = 0;
        foreach (var u in package.Users)
        {
            var norm = u.UserName.Trim().ToUpperInvariant();
            if (!userByNorm.TryGetValue(norm, out var user))
            {
                user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = u.UserName.Trim(),
                    NormalizedUserName = norm,
                    FullName = u.FullName.Trim(),
                    PasswordHash = u.PasswordHash,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    IsActive = u.IsActive,
                    LockoutEnabled = true,
                };
                db.Users.Add(user);
                userByNorm[norm] = user;
            }
            else
            {
                user.FullName = u.FullName.Trim();
                user.IsActive = u.IsActive;
                if (!string.IsNullOrEmpty(u.PasswordHash))
                {
                    user.PasswordHash = u.PasswordHash;
                }
            }

            await db.SaveChangesAsync(ct);

            if (!string.IsNullOrWhiteSpace(u.RoleName) &&
                roleByNorm.TryGetValue(u.RoleName.Trim().ToUpperInvariant(), out var role))
            {
                var currentMappings = existingUserRoles.Where(ur => ur.UserId == user.Id).ToList();
                if (currentMappings.All(ur => ur.RoleId != role.Id) || currentMappings.Count != 1)
                {
                    foreach (var old in currentMappings)
                    {
                        db.UserRoles.Remove(old);
                        existingUserRoles.Remove(old);
                    }

                    var mapping = new IdentityUserRole<Guid> { UserId = user.Id, RoleId = role.Id };
                    db.UserRoles.Add(mapping);
                    existingUserRoles.Add(mapping);
                }
            }

            usersSynced++;
        }

        // 7. Record branch pricing tier & sync timestamp
        var syncedAt = DateTime.UtcNow;
        var settings = await EnsureSettingsAsync(ct);
        settings.RecordHqSync(package.BranchName, package.PriceTier, syncedAt);
        await db.SaveChangesAsync(ct);

        settingsProvider.Invalidate();
        cache.Remove(GetCatalogLookupsQueryHandler.CacheKey);

        return Result<BranchPullSummaryDto>.Success(new BranchPullSummaryDto(
            package.BranchName,
            package.PriceTier,
            package.Categories.Count,
            productsSynced,
            package.Roles.Count,
            usersSynced,
            syncedAt));
    }

    public async Task<Result<BranchPullSummaryDto>> PullFromHqAsync(CancellationToken ct = default)
    {
        var settings = await db.BusinessSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        if (settings is null || string.IsNullOrWhiteSpace(settings.HqUrl))
        {
            return Result<BranchPullSummaryDto>.Failure(BranchErrors.HqUrlRequired);
        }

        if (string.IsNullOrWhiteSpace(settings.BranchCode))
        {
            return Result<BranchPullSummaryDto>.Failure(BranchErrors.CodeRequired);
        }

        if (string.IsNullOrWhiteSpace(settings.BranchSyncKey))
        {
            return Result<BranchPullSummaryDto>.Failure(BranchErrors.SyncKeyRequired);
        }

        var endpoint = $"{settings.HqUrl.TrimEnd('/')}/api/hq/sync/package";
        var client = httpClient ?? SharedHttp;

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, endpoint);
            req.Headers.TryAddWithoutValidation("X-Branch-Code", settings.BranchCode);
            req.Headers.TryAddWithoutValidation("X-Sync-Key", settings.BranchSyncKey);

            using var resp = await client.SendAsync(req, ct);
            if (resp.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
            {
                return Result<BranchPullSummaryDto>.Failure(BranchErrors.SyncUnauthorized);
            }

            if (resp.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return Result<BranchPullSummaryDto>.Failure(BranchErrors.SyncNotHq);
            }

            if (!resp.IsSuccessStatusCode)
            {
                return Result<BranchPullSummaryDto>.Failure(BranchErrors.SyncFailed);
            }

            var package = await resp.Content.ReadFromJsonAsync<HqSyncPackageDto>(cancellationToken: ct);
            if (package is null)
            {
                return Result<BranchPullSummaryDto>.Failure(BranchErrors.SyncFailed);
            }

            return await ApplyPackageAsync(package, ct);
        }
        catch (Exception)
        {
            return Result<BranchPullSummaryDto>.Failure(BranchErrors.SyncFailed);
        }
    }

    private async Task<BusinessSettings> EnsureSettingsAsync(CancellationToken ct)
    {
        var settings = await db.BusinessSettings.FirstOrDefaultAsync(ct);
        if (settings is not null)
        {
            return settings;
        }

        settings = BusinessSettings.CreateDefault();
        db.BusinessSettings.Add(settings);
        return settings;
    }

    private static bool FixedEquals(string expected, string actual)
    {
        var a = Encoding.UTF8.GetBytes(expected);
        var b = Encoding.UTF8.GetBytes(actual);
        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}
