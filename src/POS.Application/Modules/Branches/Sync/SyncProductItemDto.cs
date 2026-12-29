using POS.Domain.Catalog;

namespace POS.Application.Modules.Branches.Sync;

public sealed record SyncProductItemDto(
    string Name,
    string Sku,
    string? Barcode,
    string? ExtraBarcodes,
    string? Description,
    string CategoryName,
    string? BrandName,
    string UnitName,
    decimal PurchaseCost,
    decimal SellingPrice,
    decimal? SellingPrice2,
    decimal? SellingPrice3,
    decimal? SellingPrice4,
    decimal MinimumStock,
    decimal? TaxRatePercent,
    bool DiscountAllowed,
    string? PackName,
    decimal PackSize,
    ProductType Type,
    bool IsActive);
