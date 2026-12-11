using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Reports.Queries.BalancesReport;

public sealed record BalancesReportQuery : IQuery<BalancesReportDto>, IRequirePermission
{
    public string Permission => Permissions.ReportsView;
}
