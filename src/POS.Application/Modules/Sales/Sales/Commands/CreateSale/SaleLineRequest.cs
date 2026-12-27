namespace POS.Application.Modules.Sales.Sales.Commands.CreateSale;

/// <summary>What the cashier chose: the product, the quantity and any line discount. The price always comes from the catalog.</summary>
public sealed record SaleLineRequest(int ProductId, decimal Quantity, decimal Discount, string? Note = null);
