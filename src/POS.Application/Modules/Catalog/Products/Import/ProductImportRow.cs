namespace POS.Application.Modules.Catalog.Products.Import;

/// <summary>One line of an import file. Numbers stay as the raw cell text; the handler parses them.</summary>
public sealed record ProductImportRow(
    int RowNumber,
    string Name,
    string Sku,
    string? Barcode,
    string Category,
    string? Brand,
    string Unit,
    string? PurchaseCost,
    string? SellingPrice,
    string? MinimumStock,
    string? Description);
