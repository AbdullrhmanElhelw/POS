using Microsoft.Extensions.Caching.Memory;
using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed class BulkSaveLookupsCommandHandler(
    ILookupRepository repository,
    IUnitOfWork unitOfWork,
    IMemoryCache cache) : IRequestHandler<BulkSaveLookupsCommand, Result<BulkLookupResult>>
{
    public async Task<Result<BulkLookupResult>> Handle(BulkSaveLookupsCommand request, CancellationToken cancellationToken)
    {
        var existing = await repository.ListAsync(request.Kind, cancellationToken);
        var existingNames = new HashSet<string>(existing.Select(r => r.Name.Trim()), StringComparer.OrdinalIgnoreCase);
        var topCategoriesByName = existing
            .Where(r => r.ParentId is null)
            .ToDictionary(r => r.Name.Trim(), r => r.Id, StringComparer.OrdinalIgnoreCase);
        var topCategoryIds = new HashSet<int>(existing.Where(r => r.ParentId is null).Select(r => r.Id));

        var seenInBatch = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var newTopLevelInBatch = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var results = new List<BulkLookupRowResult>(request.Items.Count);
        var toInsert = new List<(string Name, string? Symbol, int? ParentId, string? ParentName)>();

        foreach (var item in request.Items)
        {
            var name = item.Name?.Trim() ?? string.Empty;
            var symbol = item.Symbol?.Trim();
            var parentName = item.ParentName?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                results.Add(new BulkLookupRowResult(item.RowNumber, name, symbol, parentName, BulkLookupRowStatus.Invalid, "Lookups.Bulk.NameRequired"));
                continue;
            }

            if (request.Kind == LookupKind.Unit && string.IsNullOrWhiteSpace(symbol))
            {
                results.Add(new BulkLookupRowResult(item.RowNumber, name, symbol, parentName, BulkLookupRowStatus.Invalid, "Lookups.Bulk.SymbolRequired"));
                continue;
            }

            if (existingNames.Contains(name) || !seenInBatch.Add(name))
            {
                results.Add(new BulkLookupRowResult(item.RowNumber, name, symbol, parentName, BulkLookupRowStatus.Skipped));
                continue;
            }

            int? resolvedParentId = null;
            string? resolvedParentName = null;
            if (request.Kind == LookupKind.Category)
            {
                if (item.ParentId is { } pid)
                {
                    if (!topCategoryIds.Contains(pid))
                    {
                        results.Add(new BulkLookupRowResult(item.RowNumber, name, symbol, parentName, BulkLookupRowStatus.Invalid, "Lookups.Bulk.ParentInvalid"));
                        continue;
                    }

                    resolvedParentId = pid;
                    resolvedParentName = existing.FirstOrDefault(r => r.Id == pid)?.Name;
                }
                else if (!string.IsNullOrWhiteSpace(parentName))
                {
                    if (topCategoriesByName.TryGetValue(parentName, out var existingParentId))
                    {
                        resolvedParentId = existingParentId;
                        resolvedParentName = parentName;
                    }
                    else if (newTopLevelInBatch.Contains(parentName))
                    {
                        resolvedParentName = parentName;
                    }
                    else
                    {
                        results.Add(new BulkLookupRowResult(item.RowNumber, name, symbol, parentName, BulkLookupRowStatus.Invalid, "Lookups.Bulk.ParentInvalid"));
                        continue;
                    }
                }
                else
                {
                    newTopLevelInBatch.Add(name);
                }
            }

            results.Add(new BulkLookupRowResult(item.RowNumber, name, symbol, resolvedParentName, BulkLookupRowStatus.Ready));
            toInsert.Add((name, symbol, resolvedParentId, resolvedParentName));
        }

        var committed = false;
        if (request.Commit && toInsert.Count > 0)
        {
            var deferredChildren = new List<(string Name, string ParentName)>();
            foreach (var entry in toInsert)
            {
                if (request.Kind == LookupKind.Category && entry.ParentId is null && !string.IsNullOrWhiteSpace(entry.ParentName))
                {
                    deferredChildren.Add((entry.Name, entry.ParentName));
                    continue;
                }

                await repository.SaveAsync(request.Kind, null, entry.Name, entry.Symbol, cancellationToken, entry.ParentId);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (deferredChildren.Count > 0)
            {
                var refreshed = await repository.ListAsync(LookupKind.Category, cancellationToken);
                var refreshedTop = refreshed
                    .Where(r => r.ParentId is null)
                    .ToDictionary(r => r.Name.Trim(), r => r.Id, StringComparer.OrdinalIgnoreCase);

                foreach (var child in deferredChildren)
                {
                    if (refreshedTop.TryGetValue(child.ParentName, out var parentId))
                    {
                        await repository.SaveAsync(LookupKind.Category, null, child.Name, null, cancellationToken, parentId);
                    }
                }

                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            cache.Remove(GetCatalogLookupsQueryHandler.CacheKey);
            committed = true;
        }

        var readyCount = results.Count(r => r.Status == BulkLookupRowStatus.Ready);
        var skippedCount = results.Count(r => r.Status == BulkLookupRowStatus.Skipped);
        var invalidCount = results.Count(r => r.Status == BulkLookupRowStatus.Invalid);

        return Result<BulkLookupResult>.Success(new BulkLookupResult(results, readyCount, skippedCount, invalidCount, committed));
    }
}
