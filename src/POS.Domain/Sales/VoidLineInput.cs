namespace POS.Domain.Sales;

/// <summary>Input for partially voiding a quantity of a single product on an invoice.</summary>
public sealed record VoidLineInput(int ProductId, decimal Quantity);
