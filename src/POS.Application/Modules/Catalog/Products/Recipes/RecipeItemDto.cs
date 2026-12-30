namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed record RecipeItemDto(
    int IngredientProductId,
    string IngredientName,
    string UnitSymbol,
    decimal IngredientUnitCost,
    decimal Quantity)
{
    public decimal LineCost => decimal.Round(IngredientUnitCost * Quantity, 4, MidpointRounding.AwayFromZero);
}
