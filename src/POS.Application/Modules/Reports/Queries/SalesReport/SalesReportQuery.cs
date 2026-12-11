using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Reports.Queries.SalesReport;

public sealed record SalesReportQuery(DateTime From, DateTime To) : IQuery<SalesReportDto>, IRequirePermission
{
    public string Permission => Permissions.ReportsView;
}
