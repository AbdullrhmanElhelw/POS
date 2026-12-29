using FluentValidation;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Validation;

/// <summary>Rules that need the database: unique codes and existing category, brand and unit.</summary>
public sealed class ProductReferencesValidator<T> : AbstractValidator<T> where T : IProductFields
{
    public ProductReferencesValidator(ICatalogRepository repository)
    {
        RuleFor(x => x).MustAsync(async (x, ct) =>
                string.IsNullOrWhiteSpace(x.Sku) || !await repository.SkuExistsAsync(x.Sku.Trim(), x.ExcludedProductId, ct))
            .WithMessage(CatalogErrors.SkuDuplicate);

        RuleFor(x => x).MustAsync(async (x, ct) =>
                string.IsNullOrWhiteSpace(x.Barcode) || !await repository.BarcodeExistsAsync(x.Barcode.Trim(), x.ExcludedProductId, ct))
            .WithMessage(CatalogErrors.BarcodeDuplicate);

        RuleFor(x => x).MustAsync(async (x, ct) =>
            {
                foreach (var code in Product.ParseBarcodes(x.ExtraBarcodes))
                {
                    if (await repository.BarcodeExistsAsync(code, x.ExcludedProductId, ct))
                    {
                        return false;
                    }
                }

                return true;
            })
            .WithMessage(CatalogErrors.BarcodeDuplicate);

        RuleFor(x => x.CategoryId).MustAsync((id, ct) => repository.CategoryExistsAsync(id, ct))
            .WithMessage(CatalogErrors.CategoryNotFound);

        RuleFor(x => x.BrandId).MustAsync(async (id, ct) => id is null || await repository.BrandExistsAsync(id.Value, ct))
            .WithMessage(CatalogErrors.BrandNotFound);

        RuleFor(x => x.UnitId).MustAsync((id, ct) => repository.UnitExistsAsync(id, ct))
            .WithMessage(CatalogErrors.UnitNotFound);
    }
}
