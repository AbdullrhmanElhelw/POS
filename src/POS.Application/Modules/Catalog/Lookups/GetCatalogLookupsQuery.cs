using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Lookups;

public sealed record GetCatalogLookupsQuery : IQuery<CatalogLookups>, IRequirePermission
{
    public string Permission => Permissions.ProductsView;
    public IReadOnlyList<string>? AlternativePermissions =>
        [Permissions.CatalogLookupsView, Permissions.CatalogLookupsManage, Permissions.PrintersManage];
}
