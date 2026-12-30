using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.BusinessDay;

public sealed record CloseBusinessDayCommand(int ShiftId, decimal CountedAmount)
    : ICommand<ClosedBusinessDayDto>, IRequirePermission
{
    public string Permission => Permissions.CashShiftClose;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.CashManage];
}
