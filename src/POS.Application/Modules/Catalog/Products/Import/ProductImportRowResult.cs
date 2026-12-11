namespace POS.Application.Modules.Catalog.Products.Import;

public sealed record ProductImportRowResult(int RowNumber, string Sku, string Name, ProductImportStatus Status, string? Error);
