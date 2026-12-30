using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Recipes;

public sealed record GetProductRecipeQuery(int ProductId) : IQuery<ProductRecipeDto>, IRequirePermission
{
    public string Permission => Permissions.ProductsView;
}
