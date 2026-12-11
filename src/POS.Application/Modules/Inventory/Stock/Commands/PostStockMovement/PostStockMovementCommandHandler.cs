using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;

public sealed class PostStockMovementCommandHandler(StockLedger ledger, IUnitOfWork unitOfWork)
    : IRequestHandler<PostStockMovementCommand, Result>
{
    public Task<Result> Handle(PostStockMovementCommand request, CancellationToken cancellationToken) =>
        ConcurrencyRetry.RunAsync(
            unitOfWork,
            () => ledger.ApplyAsync(
                request.ProductId, request.WarehouseId, request.Type, request.Quantity, request.Reference, request.Note, cancellationToken),
            cancellationToken);
}
