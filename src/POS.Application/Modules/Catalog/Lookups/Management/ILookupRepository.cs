namespace POS.Application.Modules.Catalog.Lookups.Management;

/// <summary>Persistence contract for managing categories, brands and units.</summary>
public interface ILookupRepository
{
    Task<IReadOnlyList<LookupRow>> ListAsync(LookupKind kind, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(LookupKind kind, string name, int? excludeId, CancellationToken cancellationToken);

    /// <summary>Creates (id is null) or renames one entry. Returns false when the entry does not exist.</summary>
    Task<bool> SaveAsync(LookupKind kind, int? id, string name, string? symbol, CancellationToken cancellationToken, int? parentId = null);

    /// <summary>A category may sit under a top-level category only, never under itself, and a category that has children stays top-level.</summary>
    Task<bool> ParentIsValidAsync(int? id, int parentId, CancellationToken cancellationToken);

    /// <summary>True when products (or child categories) still use the entry.</summary>
    Task<bool> IsInUseAsync(LookupKind kind, int id, CancellationToken cancellationToken);

    Task<bool> RemoveAsync(LookupKind kind, int id, CancellationToken cancellationToken);
}
