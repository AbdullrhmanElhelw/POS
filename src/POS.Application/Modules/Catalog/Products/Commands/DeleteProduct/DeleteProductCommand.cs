using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(int Id) : ICommand, IRequirePermission
{
    public string Permission => Permissions.ProductsDeactivate;
}
