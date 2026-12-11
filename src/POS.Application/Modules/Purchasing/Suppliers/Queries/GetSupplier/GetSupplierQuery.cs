using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Queries.GetSupplier;

public sealed record GetSupplierQuery(int SupplierId) : IQuery<SupplierDto>, IRequirePermission
{
    public string Permission => Permissions.PurchasesView;
}
