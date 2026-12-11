using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;

public sealed class GetDashboardSummaryQueryHandler(IDashboardReader reader)
    : IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryDto>>
{
    public async Task<Result<DashboardSummaryDto>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var todayStartUtc = DateTime.Now.Date.ToUniversalTime();
        return Result<DashboardSummaryDto>.Success(await reader.GetSummaryAsync(todayStartUtc, cancellationToken));
    }
}
