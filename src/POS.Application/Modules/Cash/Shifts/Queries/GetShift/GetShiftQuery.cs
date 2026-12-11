using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Shifts.Queries.GetShift;

public sealed record GetShiftQuery(int ShiftId) : IQuery<CashShiftDto>, IRequirePermission
{
    public string Permission => Permissions.CashView;
}
