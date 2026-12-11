using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Commands.SetProductActive;

public sealed record SetProductActiveCommand(int ProductId, bool IsActive) : ICommand, IRequirePermission
{
    public string Permission => Permissions.ProductsDeactivate;
}
