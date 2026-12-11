namespace POS.Application.Modules.Dashboard;

public sealed record OpenShiftDto(int ShiftId, string Register, string Cashier, DateTime OpenedAtUtc, decimal ExpectedAmount);
