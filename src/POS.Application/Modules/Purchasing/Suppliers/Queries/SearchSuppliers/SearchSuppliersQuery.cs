using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Queries.SearchSuppliers;

public sealed record SearchSuppliersQuery : IQuery<PagedResult<SupplierDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public bool IncludeInactive { get; init; }
    public bool OwedOnly { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.PurchasesView;
}
