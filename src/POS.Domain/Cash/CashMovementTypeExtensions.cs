namespace POS.Domain.Cash;

public static class CashMovementTypeExtensions
{
    /// <summary>True when the movement puts cash into the drawer.</summary>
    public static bool IsInflow(this CashMovementType type) => type is CashMovementType.Sale or CashMovementType.Deposit;

    /// <summary>True for the movements a person may record by hand; sales, expenses and refunds come from their own workflows.</summary>
    public static bool IsManual(this CashMovementType type) => type is CashMovementType.Deposit or CashMovementType.Withdrawal;
}
