using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Dashboard;
using POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;

namespace POS.Web.Components.Shared;

/// <summary>Header bell: products at or below their minimum, and shifts open for more than 12 hours.</summary>
public partial class NotificationBell
{
    private static readonly TimeSpan LongShift = TimeSpan.FromHours(12);

    private int _lowStock;
    private IReadOnlyList<OpenShiftDto> _longShifts = [];

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private int Count => (_lowStock > 0 ? 1 : 0) + _longShifts.Count;

    protected override async Task InitializeAsync()
    {
        var summary = await Sender.Send(new GetDashboardSummaryQuery());
        if (summary.Value is { } value)
        {
            _lowStock = value.LowStockItems;
            _longShifts = value.OpenShifts.Where(s => DateTime.UtcNow - s.OpenedAtUtc > LongShift).ToList();
        }
    }

    private static int Hours(OpenShiftDto shift) => (int)(DateTime.UtcNow - shift.OpenedAtUtc).TotalHours;
}
