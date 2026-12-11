using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Purchasing;

using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Common;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Purchasing.Orders.Commands.ReceivePurchaseOrder;

public sealed class ReceivePurchaseOrderCommandHandler(
    IPurchasingRepository repository,
    StockLedger ledger,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<ReceivePurchaseOrderCommand, Result>
{
    public Task<Result> Handle(ReceivePurchaseOrderCommand request, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(unitOfWork, () => ReceiveAsync(request, cancellationToken), cancellationToken);

    private async Task ReceiveAsync(ReceivePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetOrderAsync(request.OrderId, cancellationToken)
            ?? throw new DomainException(PurchasingErrors.OrderNotFound);

        var lines = request.Lines.Select(l => new ReceivedLine(l.ProductId, l.Quantity)).ToList();
        var receipt = order.Receive(lines, request.SupplierInvoiceNumber, currentUser.UserId);
        repository.AddReceipt(receipt);

        foreach (var item in receipt.Items)
        {
            await ledger.ApplyAsync(
                item.ProductId, order.WarehouseId, StockMovementType.PurchaseReceipt, item.Quantity, receipt.Number, order.Number, cancellationToken);
        }
    }
}
