namespace POS.Application.Modules.Catalog.Products;

public sealed record ProductDto(
    int Id,
    string Name,
    string Sku,
    string? Barcode,
    string? Description,
    int CategoryId,
    string CategoryName,
    int? BrandId,
    string? BrandName,
    int UnitId,
    string UnitSymbol,
    decimal PurchaseCost,
    decimal SellingPrice,
    decimal MinimumStock,
    bool IsActive,
    string? ImageFileName = null,
    string? ExtraBarcodes = null,
    decimal? TaxRatePercent = null,
    bool DiscountAllowed = true,
    string? PackName = null,
    decimal PackSize = 1);
