using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Sales.Sales.Queries.GetSale;

public sealed record GetSaleQuery(int SaleId) : IQuery<SaleDto>, IRequirePermission
{
    public string Permission => Permissions.SalesView;
}
