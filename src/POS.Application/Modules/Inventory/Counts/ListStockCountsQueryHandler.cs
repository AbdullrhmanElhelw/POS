using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Inventory.Counts;

public sealed class ListStockCountsQueryHandler(IStockCountRepository repository)
    : IRequestHandler<ListStockCountsQuery, Result<IReadOnlyList<StockCountDto>>>
{
    public async Task<Result<IReadOnlyList<StockCountDto>>> Handle(ListStockCountsQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyList<StockCountDto>>.Success(await repository.ListAsync(cancellationToken));
}
