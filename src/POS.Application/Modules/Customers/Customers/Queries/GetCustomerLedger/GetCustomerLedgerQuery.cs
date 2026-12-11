using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Queries.GetCustomerLedger;

public sealed record GetCustomerLedgerQuery(int CustomerId, int Page = 1, int PageSize = 20)
    : IQuery<PagedResult<LedgerEntryDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string Permission => Permissions.CustomersView;
}
