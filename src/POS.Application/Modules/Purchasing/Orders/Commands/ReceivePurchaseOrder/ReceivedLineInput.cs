namespace POS.Application.Modules.Purchasing.Orders.Commands.ReceivePurchaseOrder;

public sealed record ReceivedLineInput(int ProductId, decimal Quantity);
