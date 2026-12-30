using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed record ListLookupsQuery(LookupKind Kind) : IQuery<IReadOnlyList<LookupRow>>, IRequirePermission
{
    public string Permission => Permissions.CatalogLookupsView;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.CatalogLookupsManage, Permissions.ProductsView];
}
