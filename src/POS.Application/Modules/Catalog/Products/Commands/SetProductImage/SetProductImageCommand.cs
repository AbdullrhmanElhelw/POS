using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Commands.SetProductImage;

/// <summary>Sets the product picture. A null <see cref="Content"/> removes the current picture.</summary>
public sealed record SetProductImageCommand(int ProductId, byte[]? Content, string? ContentType)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.ProductsUpdate;
}
