using POS.Application.Common.Messaging;
using POS.Application.Common.Paging;
using POS.Domain.Cash;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Queries.SearchShifts;

public sealed record SearchShiftsQuery : IQuery<PagedResult<CashShiftDto>>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public int? RegisterId { get; init; }
    public CashShiftStatus? Status { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.CashView;
}
