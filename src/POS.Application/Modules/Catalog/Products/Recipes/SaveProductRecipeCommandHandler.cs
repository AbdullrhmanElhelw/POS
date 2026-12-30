using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed class SaveProductRecipeCommandHandler(ICatalogRepository catalog, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveProductRecipeCommand, Result<ProductRecipeDto>>
{
    public async Task<Result<ProductRecipeDto>> Handle(SaveProductRecipeCommand request, CancellationToken cancellationToken)
    {
        var product = await catalog.GetProductWithRecipeAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result<ProductRecipeDto>.Failure(CatalogErrors.ProductNotFound);
        }

        var ingredientIds = request.Items.Select(i => i.IngredientProductId).Distinct().ToList();
        var ingredients = ingredientIds.Count == 0
            ? new Dictionary<int, Product>()
            : (await catalog.GetProductsByIdsAsync(ingredientIds, cancellationToken)).ToDictionary(p => p.Id);

        if (ingredientIds.Any(id => !ingredients.ContainsKey(id)))
        {
            return Result<ProductRecipeDto>.Failure(CatalogErrors.RecipeIngredientNotFound);
        }

        product.SetRecipe(request.Items.Select(i => (i.IngredientProductId, i.Quantity)));

        if (request.UpdateProductCost && request.Items.Count > 0)
        {
            var calculatedCost = decimal.Round(
                request.Items.Sum(i => ingredients[i.IngredientProductId].PurchaseCost.Amount * i.Quantity),
                4,
                MidpointRounding.AwayFromZero);
            product.ChangePricing(calculatedCost, product.SellingPrice.Amount);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        var updated = await catalog.GetProductRecipeAsync(product.Id, cancellationToken);
        return updated is null
            ? Result<ProductRecipeDto>.Failure(CatalogErrors.ProductNotFound)
            : Result<ProductRecipeDto>.Success(updated);
    }
}
