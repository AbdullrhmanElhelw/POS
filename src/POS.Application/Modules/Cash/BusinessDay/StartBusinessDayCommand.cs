using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.BusinessDay;

public sealed record StartBusinessDayCommand(int? RegisterId = null, decimal OpeningAmount = 0m)
    : ICommand<int>, IRequirePermission
{
    public string Permission => Permissions.CashShiftOpen;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.SalesCreate, Permissions.CashManage];
}
