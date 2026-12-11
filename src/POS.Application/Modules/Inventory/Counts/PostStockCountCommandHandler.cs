using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Inventory.Stock;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Counts;

public sealed class PostStockCountCommandHandler(
    IStockCountRepository counts, IInventoryRepository inventory, StockLedger ledger, IUnitOfWork unitOfWork)
    : IRequestHandler<PostStockCountCommand, Result>
{
    public async Task<Result> Handle(PostStockCountCommand request, CancellationToken cancellationToken)
    {
        var failure = default(string);

        var result = await ConcurrencyRetry.RunAsync(
            unitOfWork,
            async () =>
            {
                failure = null;
                var count = await counts.GetAsync(request.CountId, cancellationToken);
                if (count is null)
                {
                    failure = InventoryErrors.CountNotFound;
                    return;
                }

                var counted = count.Lines.Where(l => l.CountedQuantity is not null).ToList();
                if (counted.Count == 0)
                {
                    failure = InventoryErrors.CountNothingCounted;
                    return;
                }

                // Compare against the stock as it is now, so sales made during the count are not undone.
                var differences = new Dictionary<int, decimal>();
                foreach (var line in counted)
                {
                    var balance = await inventory.GetBalanceAsync(line.ProductId, count.WarehouseId, cancellationToken);
                    var difference = line.CountedQuantity!.Value - (balance?.Quantity ?? 0m);
                    differences[line.ProductId] = difference;
                    if (difference != 0)
                    {
                        var type = difference > 0 ? StockMovementType.PositiveAdjustment : StockMovementType.NegativeAdjustment;
                        await ledger.ApplyAsync(
                            line.ProductId, count.WarehouseId, type, Math.Abs(difference), count.Reference, count.Note, cancellationToken);
                    }
                }

                count.MarkPosted(differences);
            },
            cancellationToken);

        return failure is not null ? Result.Failure(failure) : result;
    }
}
