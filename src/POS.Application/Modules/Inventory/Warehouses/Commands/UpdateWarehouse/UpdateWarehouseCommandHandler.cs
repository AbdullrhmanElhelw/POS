using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Warehouses.Commands.UpdateWarehouse;

public sealed class UpdateWarehouseCommandHandler(IInventoryRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWarehouseCommand, Result>
{
    public async Task<Result> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await repository.GetWarehouseAsync(request.Id, cancellationToken);
        if (warehouse is null)
        {
            return Result.Failure(InventoryErrors.WarehouseNotFound);
        }

        warehouse.Rename(request.Name, request.Code);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
