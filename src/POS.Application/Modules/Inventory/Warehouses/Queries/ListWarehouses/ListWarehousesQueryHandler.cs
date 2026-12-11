using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Inventory.Warehouses.Queries.ListWarehouses;

public sealed class ListWarehousesQueryHandler(IInventoryRepository repository)
    : IRequestHandler<ListWarehousesQuery, Result<IReadOnlyList<WarehouseDto>>>
{
    public async Task<Result<IReadOnlyList<WarehouseDto>>> Handle(ListWarehousesQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyList<WarehouseDto>>.Success(await repository.ListWarehousesAsync(request.IncludeInactive, cancellationToken));
}
