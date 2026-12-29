namespace POS.Domain.Settings;

/// <summary>Determines whether the business operates by individual cashier shifts or daily open/close.</summary>
public enum WorkMode
{
    Shifts = 0,
    DailyClose = 1,
}
