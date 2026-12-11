using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Warehouses.Queries.GetWarehouse;

public sealed class GetWarehouseQueryHandler(IInventoryRepository repository)
    : IRequestHandler<GetWarehouseQuery, Result<WarehouseDto>>
{
    public async Task<Result<WarehouseDto>> Handle(GetWarehouseQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await repository.GetWarehouseDtoAsync(request.WarehouseId, cancellationToken);
        return warehouse is null
            ? Result<WarehouseDto>.Failure(InventoryErrors.WarehouseNotFound)
            : Result<WarehouseDto>.Success(warehouse);
    }
}
