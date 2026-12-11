using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;

public sealed record SearchCustomersQuery : IQuery<PagedResult<CustomerDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public bool IncludeInactive { get; init; }
    public bool OwingOnly { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.CustomersView;
}
