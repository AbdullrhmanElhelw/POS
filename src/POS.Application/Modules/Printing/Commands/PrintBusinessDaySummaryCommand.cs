using POS.Application.Common.Messaging;
using POS.Domain.Identity;
using POS.Domain.Settings;

namespace POS.Application.Modules.Printing.Commands;

public sealed record PrintBusinessDaySummaryCommand(
    int ShiftId,
    DateOnly BusinessDate,
    DateOnly NextBusinessDate,
    bool Arabic = true,
    PrinterMode? OverridePrinterMode = null,
    string? OverridePrinterTarget = null) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CashShiftClose;
    public IReadOnlyList<string>? AlternativePermissions => [Permissions.CashManage, Permissions.CashView, Permissions.SalesCreate];
}
