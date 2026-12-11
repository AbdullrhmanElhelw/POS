using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Reports.Queries.BalancesReport;

public sealed class BalancesReportQueryHandler(IReportsRepository repository) : IRequestHandler<BalancesReportQuery, Result<BalancesReportDto>>
{
    public async Task<Result<BalancesReportDto>> Handle(BalancesReportQuery request, CancellationToken cancellationToken) =>
        Result<BalancesReportDto>.Success(await repository.GetBalancesReportAsync(cancellationToken));
}
