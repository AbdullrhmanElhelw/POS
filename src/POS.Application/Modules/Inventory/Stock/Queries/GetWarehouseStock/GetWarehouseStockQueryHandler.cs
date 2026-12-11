using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Inventory.Stock.Queries.GetWarehouseStock;

public sealed class GetWarehouseStockQueryHandler(IInventoryRepository repository)
    : IRequestHandler<GetWarehouseStockQuery, Result<IReadOnlyDictionary<int, decimal>>>
{
    public async Task<Result<IReadOnlyDictionary<int, decimal>>> Handle(GetWarehouseStockQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyDictionary<int, decimal>>.Success(
            await repository.GetQuantitiesAsync(request.WarehouseId, request.ProductIds, cancellationToken));
}
