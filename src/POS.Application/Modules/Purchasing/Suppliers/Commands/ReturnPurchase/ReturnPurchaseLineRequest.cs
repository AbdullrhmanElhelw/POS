namespace POS.Application.Modules.Purchasing.Suppliers.Commands.ReturnPurchase;

public sealed record ReturnPurchaseLineRequest(int ProductId, decimal Quantity, decimal UnitCost);
