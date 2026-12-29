using System.ComponentModel.DataAnnotations;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;

namespace POS.Web.Models;

/// <summary>Mutable form state for the product editor. Validation lives in the Application layer.</summary>
public sealed class ProductFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string? ExtraBarcodes { get; set; }

    public decimal? TaxRatePercent { get; set; }

    public bool DiscountAllowed { get; set; } = true;
    public string? PackName { get; set; }
    public decimal PackSize { get; set; } = 1;
    public string? Description { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Validation.Required")]
    public int CategoryId { get; set; }
    public int? BrandId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Validation.Required")]
    public int UnitId { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal PurchaseCost { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal SellingPrice { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal? SellingPrice2 { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal? SellingPrice3 { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal? SellingPrice4 { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal MinimumStock { get; set; }
    public POS.Domain.Catalog.ProductType Type { get; set; } = POS.Domain.Catalog.ProductType.Sellable;

    public static ProductFormModel From(ProductDto product) => new()
    {
        Name = product.Name,
        Sku = product.Sku,
        Barcode = product.Barcode,
        ExtraBarcodes = product.ExtraBarcodes is null ? null : string.Join("\n", product.ExtraBarcodes.Split(';', StringSplitOptions.RemoveEmptyEntries)),
        Description = product.Description,
        CategoryId = product.CategoryId,
        BrandId = product.BrandId,
        UnitId = product.UnitId,
        PurchaseCost = product.PurchaseCost,
        SellingPrice = product.SellingPrice,
        SellingPrice2 = product.SellingPrice2,
        SellingPrice3 = product.SellingPrice3,
        SellingPrice4 = product.SellingPrice4,
        MinimumStock = product.MinimumStock,
        TaxRatePercent = product.TaxRatePercent,
        DiscountAllowed = product.DiscountAllowed,
        PackName = product.PackName,
        PackSize = product.PackSize,
        Type = product.Type,
    };

    public CreateProductCommand ToCreateCommand() => new()
    {
        Name = Name,
        Sku = Sku,
        Barcode = Barcode,
        ExtraBarcodes = ExtraBarcodes,
        Description = Description,
        CategoryId = CategoryId,
        BrandId = BrandId,
        UnitId = UnitId,
        PurchaseCost = PurchaseCost,
        SellingPrice = SellingPrice,
        SellingPrice2 = SellingPrice2,
        SellingPrice3 = SellingPrice3,
        SellingPrice4 = SellingPrice4,
        MinimumStock = MinimumStock,
        TaxRatePercent = TaxRatePercent,
        DiscountAllowed = DiscountAllowed,
        PackName = PackName,
        PackSize = PackSize,
        Type = Type,
    };

    public UpdateProductCommand ToUpdateCommand(int id) => new()
    {
        Id = id,
        Name = Name,
        Sku = Sku,
        Barcode = Barcode,
        ExtraBarcodes = ExtraBarcodes,
        Description = Description,
        CategoryId = CategoryId,
        BrandId = BrandId,
        UnitId = UnitId,
        PurchaseCost = PurchaseCost,
        SellingPrice = SellingPrice,
        SellingPrice2 = SellingPrice2,
        SellingPrice3 = SellingPrice3,
        SellingPrice4 = SellingPrice4,
        MinimumStock = MinimumStock,
        TaxRatePercent = TaxRatePercent,
        DiscountAllowed = DiscountAllowed,
        PackName = PackName,
        PackSize = PackSize,
        Type = Type,
    };
}
