using POS.Domain.Common;

namespace POS.Domain.Catalog;

/// <summary>One raw-material ingredient line in a sellable product's recipe (BOM).</summary>
public sealed class ProductRecipeItem : Entity
{
    private ProductRecipeItem()
    {
    }

    public int ProductId { get; private set; }

    public int IngredientProductId { get; private set; }

    public Product? IngredientProduct { get; private set; }

    public decimal Quantity { get; private set; }

    public static ProductRecipeItem Create(int productId, int ingredientProductId, decimal quantity)
    {
        if (ingredientProductId <= 0)
        {
            throw new DomainException(CatalogErrors.RecipeIngredientNotFound);
        }

        if (productId > 0 && ingredientProductId == productId)
        {
            throw new DomainException(CatalogErrors.RecipeSelfReference);
        }

        if (quantity <= 0)
        {
            throw new DomainException(CatalogErrors.RecipeQuantityInvalid);
        }

        return new ProductRecipeItem
        {
            ProductId = productId,
            IngredientProductId = ingredientProductId,
            Quantity = quantity,
        };
    }
}
