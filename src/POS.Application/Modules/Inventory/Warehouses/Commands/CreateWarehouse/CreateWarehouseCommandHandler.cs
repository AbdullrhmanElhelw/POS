using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Warehouses.Commands.CreateWarehouse;

public sealed class CreateWarehouseCommandHandler(IInventoryRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWarehouseCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = Warehouse.Create(request.Name, request.Code);
        repository.AddWarehouse(warehouse);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(warehouse.Id);
    }
}
