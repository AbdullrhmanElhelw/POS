namespace POS.Application.Modules.Catalog.Products.Validation;

/// <summary>The editable fields shared by the create and update commands, so both are validated by the same rules.</summary>
public interface IProductFields
{
    int? ExcludedProductId { get; }

    string Name { get; }

    string Sku { get; }

    string? Barcode { get; }

    string? ExtraBarcodes => null;

    string? Description { get; }

    int CategoryId { get; }

    int? BrandId { get; }

    int UnitId { get; }

    decimal PurchaseCost { get; }

    decimal SellingPrice { get; }

    decimal? SellingPrice2 => null;

    decimal? SellingPrice3 => null;

    decimal? SellingPrice4 => null;

    decimal MinimumStock { get; }
}
