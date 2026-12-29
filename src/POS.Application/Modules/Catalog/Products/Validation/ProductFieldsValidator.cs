using FluentValidation;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Validation;

/// <summary>Format rules that need no database. They mirror the invariants the Product entity enforces.</summary>
public sealed class ProductFieldsValidator<T> : AbstractValidator<T> where T : IProductFields
{
    public ProductFieldsValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(CatalogErrors.NameRequired)
            .MaximumLength(Product.NameMaxLength).WithMessage(CatalogErrors.NameTooLong);

        RuleFor(x => x.Sku)
            .MaximumLength(Product.SkuMaxLength).WithMessage(CatalogErrors.SkuTooLong);

        RuleFor(x => x.Barcode).MaximumLength(Product.BarcodeMaxLength).WithMessage(CatalogErrors.BarcodeTooLong);
        RuleFor(x => x.Description).MaximumLength(Product.DescriptionMaxLength).WithMessage(CatalogErrors.DescriptionTooLong);
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage(CatalogErrors.CategoryRequired);
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage(CatalogErrors.UnitRequired);
        RuleFor(x => x.PurchaseCost).GreaterThanOrEqualTo(0).WithMessage(CatalogErrors.CostNegative);
        RuleFor(x => x.SellingPrice).GreaterThanOrEqualTo(0).WithMessage(CatalogErrors.PriceNegative);
        When(x => x.SellingPrice2 is not null, () => RuleFor(x => x.SellingPrice2!.Value).GreaterThanOrEqualTo(0).WithMessage(CatalogErrors.PriceNegative));
        When(x => x.SellingPrice3 is not null, () => RuleFor(x => x.SellingPrice3!.Value).GreaterThanOrEqualTo(0).WithMessage(CatalogErrors.PriceNegative));
        When(x => x.SellingPrice4 is not null, () => RuleFor(x => x.SellingPrice4!.Value).GreaterThanOrEqualTo(0).WithMessage(CatalogErrors.PriceNegative));
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0).WithMessage(CatalogErrors.MinimumStockNegative);
    }
}
