namespace POS.Application.Modules.Sales.Sales.Commands.ReturnSale;

public sealed record ReturnLineRequest(int ProductId, decimal Quantity, bool Restock);
