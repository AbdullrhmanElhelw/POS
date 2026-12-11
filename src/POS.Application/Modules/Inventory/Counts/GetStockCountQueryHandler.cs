using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Counts;

public sealed class GetStockCountQueryHandler(IStockCountRepository repository)
    : IRequestHandler<GetStockCountQuery, Result<StockCountDetailDto>>
{
    public async Task<Result<StockCountDetailDto>> Handle(GetStockCountQuery request, CancellationToken cancellationToken)
    {
        var detail = await repository.GetDetailAsync(request.Id, cancellationToken);
        return detail is null
            ? Result<StockCountDetailDto>.Failure(InventoryErrors.CountNotFound)
            : Result<StockCountDetailDto>.Success(detail);
    }
}
