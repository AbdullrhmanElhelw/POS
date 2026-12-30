using FluentValidation;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed class SaveProductRecipeCommandValidator : AbstractValidator<SaveProductRecipeCommand>
{
    public SaveProductRecipeCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage(CatalogErrors.ProductNotFound);
        RuleForEach(x => x.Items).ChildRules(line =>
        {
            line.RuleFor(l => l.IngredientProductId)
                .GreaterThan(0)
                .WithMessage(CatalogErrors.RecipeIngredientNotFound);
            line.RuleFor(l => l.Quantity)
                .GreaterThan(0)
                .WithMessage(CatalogErrors.RecipeQuantityInvalid);
        });
    }
}
