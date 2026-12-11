using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Queries.GetProduct;

public sealed record GetProductQuery(int ProductId) : IQuery<ProductDto>, IRequirePermission
{
    public string Permission => Permissions.ProductsView;
}
