namespace POS.Application.Modules.Catalog.Products.Import;

public sealed record ProductImportResult(IReadOnlyList<ProductImportRowResult> Rows, bool Committed)
{
    public int ReadyCount => Rows.Count(r => r.Status == ProductImportStatus.Ready);

    public int SkippedCount => Rows.Count(r => r.Status == ProductImportStatus.Skipped);

    public int InvalidCount => Rows.Count(r => r.Status == ProductImportStatus.Invalid);
}
