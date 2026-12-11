using FluentValidation;

namespace POS.Application.Modules.Catalog.Products.Validation;

/// <summary>Base of the create and update validators: format rules first, database rules only when the format is valid.</summary>
public abstract class ProductCommandValidator<T> : AbstractValidator<T> where T : IProductFields
{
    protected ProductCommandValidator(ICatalogRepository repository)
    {
        var fields = new ProductFieldsValidator<T>();
        Include(fields);
        When(x => fields.Validate(x).IsValid, () => Include(new ProductReferencesValidator<T>(repository)));
    }
}
