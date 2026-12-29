namespace POS.Application.Modules.Sales.Sales.Commands.VoidSaleItems;

/// <summary>A single product and quantity to void from an active sale.</summary>
public sealed record VoidSaleItemRequest(int ProductId, decimal Quantity);
