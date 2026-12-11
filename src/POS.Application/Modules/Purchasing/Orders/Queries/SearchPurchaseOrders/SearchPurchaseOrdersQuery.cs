using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Orders.Queries.SearchPurchaseOrders;

/// <summary>Orders newest first. Items are only filled in by GetPurchaseOrder.</summary>
public sealed record SearchPurchaseOrdersQuery : IQuery<PagedResult<PurchaseOrderDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public PurchaseOrderStatus? Status { get; init; }
    public int? SupplierId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.PurchasesView;
}
