namespace POS.Domain.Cash;

/// <summary>Culture-neutral error codes for cash registers and shifts; each has a localized message in the UI.</summary>
public static class CashErrors
{
    public const string RegisterNameRequired = "Cash.Register.NameRequired";
    public const string RegisterNameTooLong = "Cash.Register.NameTooLong";
    public const string RegisterNameDuplicate = "Cash.Register.NameDuplicate";
    public const string RegisterNotFound = "Cash.Register.NotFound";
    public const string RegisterInactive = "Cash.Register.Inactive";
    public const string RegisterBusy = "Cash.Register.Busy";
    public const string ShiftNotFound = "Cash.Shift.NotFound";
    public const string UserRequired = "Cash.Shift.UserRequired";
    public const string UserHasOpenShift = "Cash.Shift.UserHasOpenShift";
    public const string NoOpenShift = "Cash.Shift.NoOpenShift";
    public const string DayAlreadyOpen = "Cash.Day.AlreadyOpen";
    public const string ShiftNotOpen = "Cash.Shift.NotOpen";
    public const string ShiftNotClosed = "Cash.Shift.NotClosed";
    public const string AlreadyReviewed = "Cash.Shift.AlreadyReviewed";
    public const string OpeningInvalid = "Cash.Opening.Invalid";
    public const string CountedInvalid = "Cash.Counted.Invalid";
    public const string MovementAmountInvalid = "Cash.Movement.AmountInvalid";
    public const string MovementTypeInvalid = "Cash.Movement.TypeInvalid";
    public const string MovementInsufficient = "Cash.Movement.Insufficient";
    public const string MovementTextTooLong = "Cash.Movement.TextTooLong";
}
