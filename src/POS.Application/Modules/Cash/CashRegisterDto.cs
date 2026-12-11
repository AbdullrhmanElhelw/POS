namespace POS.Application.Modules.Cash;

/// <summary><paramref name="OpenShiftId"/> is set while a shift is open on the register.</summary>
public sealed record CashRegisterDto(int Id, string Name, bool IsActive, int? OpenShiftId);
