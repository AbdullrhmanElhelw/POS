using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;

public sealed record GetDashboardSummaryQuery : IQuery<DashboardSummaryDto>, IRequirePermission
{
    string IRequirePermission.Permission => Permissions.ProductsView;
    IReadOnlyList<string>? IRequirePermission.AlternativePermissions => [Permissions.AdvisorView];
}
