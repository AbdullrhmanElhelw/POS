namespace POS.Application.Modules.Cash.BusinessDay;

public sealed record ClosedBusinessDayDto(
    int ShiftId,
    DateOnly ClosedBusinessDate,
    DateOnly NextBusinessDate);
