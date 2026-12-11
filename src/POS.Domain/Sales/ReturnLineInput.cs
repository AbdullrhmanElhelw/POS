namespace POS.Domain.Sales;

public sealed record ReturnLineInput(int ProductId, decimal Quantity, bool Restock);
