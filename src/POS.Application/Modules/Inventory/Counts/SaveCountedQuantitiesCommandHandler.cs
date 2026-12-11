using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Counts;

public sealed class SaveCountedQuantitiesCommandHandler(IStockCountRepository counts, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCountedQuantitiesCommand, Result>
{
    public async Task<Result> Handle(SaveCountedQuantitiesCommand request, CancellationToken cancellationToken)
    {
        var count = await counts.GetAsync(request.CountId, cancellationToken);
        if (count is null)
        {
            return Result.Failure(InventoryErrors.CountNotFound);
        }

        foreach (var (productId, quantity) in request.Counted)
        {
            count.SetCounted(productId, quantity);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
