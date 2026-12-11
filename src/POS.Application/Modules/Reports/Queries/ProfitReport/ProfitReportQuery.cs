using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Reports.Queries.ProfitReport;

public sealed record ProfitReportQuery(DateTime From, DateTime To) : IQuery<ProfitReportDto>, IRequirePermission
{
    public string Permission => Permissions.ReportsView;
}
