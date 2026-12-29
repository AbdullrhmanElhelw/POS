using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Settings.Printers;

public partial class KitchenRoutingSettingsBar
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public KitchenRoutingLevel Level { get; set; } = KitchenRoutingLevel.Category;
    [Parameter] public EventCallback<KitchenRoutingLevel> LevelChanged { get; set; }
    [Parameter] public bool PrintBackup { get; set; }
    [Parameter] public EventCallback<bool> PrintBackupChanged { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback OnSave { get; set; }

    private Task OnLevelChanged(ChangeEventArgs e) =>
        Enum.TryParse<KitchenRoutingLevel>(e.Value?.ToString(), out var lvl) ? LevelChanged.InvokeAsync(lvl) : Task.CompletedTask;

    private Task OnBackupChanged(ChangeEventArgs e) =>
        PrintBackupChanged.InvokeAsync(e.Value is bool b && b);
}
