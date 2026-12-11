using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Reports.Queries.StockReport;

public sealed class StockReportQueryHandler(IReportsRepository repository) : IRequestHandler<StockReportQuery, Result<StockReportDto>>
{
    public async Task<Result<StockReportDto>> Handle(StockReportQuery request, CancellationToken cancellationToken) =>
        Result<StockReportDto>.Success(await repository.GetStockReportAsync(cancellationToken));
}
