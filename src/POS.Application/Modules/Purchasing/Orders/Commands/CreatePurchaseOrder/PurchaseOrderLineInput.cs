namespace POS.Application.Modules.Purchasing.Orders.Commands.CreatePurchaseOrder;

public sealed record PurchaseOrderLineInput(int ProductId, decimal Quantity, decimal UnitCost);
