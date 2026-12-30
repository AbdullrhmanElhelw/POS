using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed record SaveProductRecipeCommand(
    int ProductId,
    IReadOnlyList<RecipeLineInput> Items,
    bool UpdateProductCost = true) : ICommand<ProductRecipeDto>, IRequirePermission
{
    public string Permission => Permissions.ProductsUpdate;
}
