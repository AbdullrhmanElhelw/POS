using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Common;
using POS.Domain.Inventory;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales.Sales.Commands.VoidSaleItems;

/// <summary>Applies partial item voids on a sale and returns voided stock quantities to inventory.</summary>
public sealed class VoidSaleItemsCommandHandler(
    ISalesRepository sales,
    StockLedger ledger,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<VoidSaleItemsCommand, Result>
{
    public Task<Result> Handle(VoidSaleItemsCommand request, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(unitOfWork, () => VoidPartialAsync(request, cancellationToken), cancellationToken);

    private async Task VoidPartialAsync(VoidSaleItemsCommand request, CancellationToken cancellationToken)
    {
        var sale = await sales.GetSaleAsync(request.SaleId, cancellationToken)
            ?? throw new DomainException(SalesErrors.NotFound);

        var lines = request.Lines
            .Where(l => l.Quantity > 0)
            .Select(l => new VoidLineInput(l.ProductId, l.Quantity))
            .ToList();

        var created = sale.VoidPartial(lines, request.Reason, currentUser.UserName);

        foreach (var item in created)
        {
            await ledger.ApplyAsync(
                item.ProductId,
                sale.WarehouseId,
                StockMovementType.PositiveAdjustment,
                item.Quantity,
                sale.Number,
                item.Reason,
                cancellationToken);
        }
    }
}
