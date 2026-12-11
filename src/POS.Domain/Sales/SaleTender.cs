namespace POS.Domain.Sales;

/// <summary>What the customer gives: cash handed over (may include change), card amount, and the part left on account.</summary>
public sealed record SaleTender(decimal CashTendered, decimal CardAmount, decimal CreditAmount);
