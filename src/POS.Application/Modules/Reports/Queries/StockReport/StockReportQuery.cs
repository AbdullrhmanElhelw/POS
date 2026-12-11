using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Reports.Queries.StockReport;

public sealed record StockReportQuery : IQuery<StockReportDto>, IRequirePermission
{
    public string Permission => Permissions.ReportsView;
}
