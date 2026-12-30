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
    decimal PackSize = 1,
    POS.Domain.Catalog.ProductType Type = POS.Domain.Catalog.ProductType.Sellable,
    decimal? SellingPrice2 = null,
    decimal? SellingPrice3 = null,
    decimal? SellingPrice4 = null,
    decimal StockQuantity = 0m)
{
    public decimal GetSellingPrice(POS.Domain.Catalog.PriceTier tier) => tier switch
    {
        POS.Domain.Catalog.PriceTier.Tier2 when SellingPrice2 is { } p2 => p2,
        POS.Domain.Catalog.PriceTier.Tier3 when SellingPrice3 is { } p3 => p3,
        POS.Domain.Catalog.PriceTier.Tier4 when SellingPrice4 is { } p4 => p4,
        _ => SellingPrice,
    };
}
