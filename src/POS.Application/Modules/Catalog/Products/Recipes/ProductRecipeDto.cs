namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed record ProductRecipeDto(
    int ProductId,
    string ProductName,
    decimal SellingPrice,
    decimal CurrentPurchaseCost,
    decimal CalculatedCost,
    IReadOnlyList<RecipeItemDto> Items)
{
    public decimal ProfitMargin => SellingPrice - CalculatedCost;

    public decimal ProfitMarginPercent => SellingPrice > 0m
        ? decimal.Round((SellingPrice - CalculatedCost) / SellingPrice * 100m, 2, MidpointRounding.AwayFromZero)
        : 0m;
}
