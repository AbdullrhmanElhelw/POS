using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Counts;

public sealed class StartStockCountCommandHandler(
    IStockCountRepository counts, IInventoryRepository inventory, IUnitOfWork unitOfWork)
    : IRequestHandler<StartStockCountCommand, Result<int>>
{
    public async Task<Result<int>> Handle(StartStockCountCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await inventory.GetWarehouseAsync(request.WarehouseId, cancellationToken);
        if (warehouse is null)
        {
            return Result<int>.Failure(InventoryErrors.WarehouseNotFound);
        }

        var snapshot = await counts.GetWarehouseSnapshotAsync(request.WarehouseId, cancellationToken);
        if (snapshot.Count == 0)
        {
            return Result<int>.Failure(InventoryErrors.CountWarehouseEmpty);
        }

        var reference = $"CNT-{DateTime.UtcNow:yyyyMMdd-HHmmss}";
        var count = StockCount.Start(reference, request.WarehouseId, request.Note, snapshot);
        counts.Add(count);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(count.Id);
    }
}
