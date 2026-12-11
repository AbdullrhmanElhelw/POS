using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock.Commands.TransferStock;

public sealed class TransferStockCommandHandler(StockLedger ledger, IUnitOfWork unitOfWork)
    : IRequestHandler<TransferStockCommand, Result>
{
    public Task<Result> Handle(TransferStockCommand request, CancellationToken cancellationToken)
    {
        // Both legs share a reference so the two ledger rows can be traced to one transfer.
        var reference = $"TRF-{Guid.NewGuid():N}"[..16];

        return ConcurrencyRetry.RunAsync(
            unitOfWork,
            async () =>
            {
                await ledger.ApplyAsync(
                    request.ProductId, request.FromWarehouseId, StockMovementType.TransferOut, request.Quantity, reference, request.Note, cancellationToken);
                await ledger.ApplyAsync(
                    request.ProductId, request.ToWarehouseId, StockMovementType.TransferIn, request.Quantity, reference, request.Note, cancellationToken);
            },
            cancellationToken);
    }
}
