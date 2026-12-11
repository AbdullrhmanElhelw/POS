using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Reports.Queries.ProfitReport;

public sealed class ProfitReportQueryHandler(IReportsRepository repository) : IRequestHandler<ProfitReportQuery, Result<ProfitReportDto>>
{
    public async Task<Result<ProfitReportDto>> Handle(ProfitReportQuery request, CancellationToken cancellationToken) =>
        Result<ProfitReportDto>.Success(await repository.GetProfitReportAsync(request.From.Date, request.To.Date, cancellationToken));
}
