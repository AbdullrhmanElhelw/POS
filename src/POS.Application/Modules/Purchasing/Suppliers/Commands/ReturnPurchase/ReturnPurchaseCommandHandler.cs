using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Common;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.ReturnPurchase;

/// <summary>Sends goods back to a supplier: stock leaves the warehouse and the amount owed to the supplier goes down, in one transaction. If the supplier was already paid, the balance becomes a credit with that supplier.</summary>
public sealed class ReturnPurchaseCommandHandler(
    IPurchasingRepository purchasing,
    IInventoryRepository inventory,
    StockLedger ledger,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<ReturnPurchaseCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ReturnPurchaseCommand request, CancellationToken cancellationToken)
    {
        PurchaseReturn? purchaseReturn = null;
        var result = await ConcurrencyRetry.RunAsync(unitOfWork, async () => purchaseReturn = await ReturnAsync(request, cancellationToken), cancellationToken);
        return result.IsSuccess && purchaseReturn is not null
            ? Result<int>.Success(purchaseReturn.Id)
            : Result<int>.FromErrors(result.Errors);
    }

    private async Task<PurchaseReturn> ReturnAsync(ReturnPurchaseCommand request, CancellationToken cancellationToken)
    {
        var supplier = await purchasing.GetSupplierAsync(request.SupplierId, cancellationToken)
            ?? throw new DomainException(PurchasingErrors.SupplierNotFound);
        _ = await inventory.GetWarehouseAsync(request.WarehouseId, cancellationToken)
            ?? throw new DomainException(InventoryErrors.WarehouseNotFound);

        var lines = request.Lines.Select(l => new PurchaseReturnLine(l.ProductId, l.Quantity, l.UnitCost)).ToList();
        var purchaseReturn = PurchaseReturn.Create(supplier.Id, request.WarehouseId, lines, request.Reason, currentUser.UserId);

        purchasing.AddReturn(purchaseReturn);
        foreach (var item in purchaseReturn.Items)
        {
            await ledger.ApplyAsync(item.ProductId, request.WarehouseId, StockMovementType.PurchaseReturn, item.Quantity, purchaseReturn.Number, request.Reason, cancellationToken);
        }

        return purchaseReturn;
    }
}
