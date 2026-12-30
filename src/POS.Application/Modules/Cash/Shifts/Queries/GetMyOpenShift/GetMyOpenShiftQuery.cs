using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Queries.GetMyOpenShift;

/// <summary>The signed-in cashier's open shift. Fails with <c>Cash.Shift.NoOpenShift</c> when there is none; sales need one.</summary>
public sealed record GetMyOpenShiftQuery : IQuery<CashShiftDto>, IRequirePermission
{
    public string Permission => Permissions.CashView;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.SalesCreate, Permissions.CashShiftOpen];
}
