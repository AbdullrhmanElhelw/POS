using POS.Application.Common.Messaging;
using POS.Application.Modules.Catalog.Products.Validation;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand : ICommand, IProductFields, IRequirePermission
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public string? Barcode { get; init; }

    public string? ExtraBarcodes { get; init; }
    public decimal? TaxRatePercent { get; init; }
    public bool DiscountAllowed { get; init; } = true;
    public string? PackName { get; init; }
    public decimal PackSize { get; init; } = 1;
    public string? Description { get; init; }
    public int CategoryId { get; init; }
    public int? BrandId { get; init; }
    public int UnitId { get; init; }
    public decimal PurchaseCost { get; init; }
    public decimal SellingPrice { get; init; }
    public decimal? SellingPrice2 { get; init; }
    public decimal? SellingPrice3 { get; init; }
    public decimal? SellingPrice4 { get; init; }
    public decimal MinimumStock { get; init; }
    public POS.Domain.Catalog.ProductType Type { get; init; } = POS.Domain.Catalog.ProductType.Sellable;

    int? IProductFields.ExcludedProductId => Id;

    string IRequirePermission.Permission => Permissions.ProductsUpdate;
}
