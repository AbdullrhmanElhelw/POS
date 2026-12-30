using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed record BulkLookupEntry(
    int RowNumber,
    string Name,
    string? Symbol = null,
    int? ParentId = null,
    string? ParentName = null);

public enum BulkLookupRowStatus
{
    Ready,
    Skipped,
    Invalid
}

public sealed record BulkLookupRowResult(
    int RowNumber,
    string Name,
    string? Symbol,
    string? ParentName,
    BulkLookupRowStatus Status,
    string? Error = null);

public sealed record BulkLookupResult(
    IReadOnlyList<BulkLookupRowResult> Rows,
    int ReadyCount,
    int SkippedCount,
    int InvalidCount,
    bool Committed);

public sealed record BulkSaveLookupsCommand(
    LookupKind Kind,
    IReadOnlyList<BulkLookupEntry> Items,
    bool Commit = true) : ICommand<BulkLookupResult>, IRequirePermission
{
    public string Permission => Permissions.CatalogLookupsManage;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.ProductsUpdate];
}
