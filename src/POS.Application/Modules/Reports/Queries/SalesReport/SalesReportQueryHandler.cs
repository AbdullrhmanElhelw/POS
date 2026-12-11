using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Reports.Queries.SalesReport;

public sealed class SalesReportQueryHandler(IReportsRepository repository) : IRequestHandler<SalesReportQuery, Result<SalesReportDto>>
{
    public async Task<Result<SalesReportDto>> Handle(SalesReportQuery request, CancellationToken cancellationToken) =>
        Result<SalesReportDto>.Success(await repository.GetSalesReportAsync(request.From.Date, request.To.Date, cancellationToken));
}
