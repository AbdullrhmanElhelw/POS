using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Products.Import;

/// <summary>Checks the rows (Commit = false) or checks them and creates the valid ones (Commit = true).</summary>
public sealed record ImportProductsCommand(IReadOnlyList<ProductImportRow> Rows, bool Commit)
    : ICommand<ProductImportResult>, IRequirePermission
{
    public const int MaxRows = 5000;

    string IRequirePermission.Permission => Permissions.ProductsCreate;
}
