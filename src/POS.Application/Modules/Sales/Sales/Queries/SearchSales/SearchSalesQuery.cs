using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Queries.SearchSales;

public sealed record SearchSalesQuery : IQuery<PagedResult<SaleListItemDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public int? CustomerId { get; init; }
    public OrderType? OrderType { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.SalesView;
}
