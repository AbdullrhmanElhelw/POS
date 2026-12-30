using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed record DeleteLookupCommand(LookupKind Kind, int Id) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CatalogLookupsManage;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.ProductsUpdate];
}
