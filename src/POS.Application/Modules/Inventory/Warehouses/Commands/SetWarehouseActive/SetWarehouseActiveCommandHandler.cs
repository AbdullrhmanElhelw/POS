using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Warehouses.Commands.SetWarehouseActive;

public sealed class SetWarehouseActiveCommandHandler(IInventoryRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SetWarehouseActiveCommand, Result>
{
    public async Task<Result> Handle(SetWarehouseActiveCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await repository.GetWarehouseAsync(request.WarehouseId, cancellationToken);
        if (warehouse is null)
        {
            return Result.Failure(InventoryErrors.WarehouseNotFound);
        }

        if (request.IsActive)
        {
            warehouse.Activate();
        }
        else
        {
            warehouse.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
