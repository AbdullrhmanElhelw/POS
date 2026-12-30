using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Delivery.Zones;

public partial class ZoneFormModal
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public bool IsEdit { get; set; }
    [Parameter] public string Name { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> NameChanged { get; set; }
    [Parameter] public decimal Fee { get; set; }
    [Parameter] public EventCallback<decimal> FeeChanged { get; set; }
    [Parameter] public bool IsActive { get; set; } = true;
    [Parameter] public EventCallback<bool> IsActiveChanged { get; set; }
    [Parameter] public IReadOnlyList<string> Errors { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private Task OnFeeChanged(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), out var value) ? FeeChanged.InvokeAsync(value) : Task.CompletedTask;

    private Task OnActiveChanged(ChangeEventArgs e) =>
        IsActiveChanged.InvokeAsync(e.Value is bool b && b);
}
