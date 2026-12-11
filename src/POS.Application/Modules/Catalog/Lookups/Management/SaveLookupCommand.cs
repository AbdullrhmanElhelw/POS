using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed record SaveLookupCommand(LookupKind Kind, int? Id, string Name, string? Symbol, int? ParentId = null)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.ProductsUpdate;
}
