using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Delivery.Dispatch;

public partial class DispatchTopBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [CascadingParameter(Name = "PosToggleSidebar")]
    public Action? ToggleSidebar { get; set; }

    [Parameter] public DateOnly Date { get; set; }
    [Parameter] public EventCallback<DateOnly> DateChanged { get; set; }
    [Parameter] public bool PendingOnly { get; set; }
    [Parameter] public EventCallback<bool> PendingOnlyChanged { get; set; }
    [Parameter] public int TotalOrders { get; set; }
    [Parameter] public bool HasOpenShift { get; set; }
    [Parameter] public EventCallback OnRefresh { get; set; }

    private Task OnDateInput(ChangeEventArgs e)
    {
        if (DateOnly.TryParse(e.Value?.ToString(), out var parsed))
        {
            return DateChanged.InvokeAsync(parsed);
        }
        return Task.CompletedTask;
    }
}
