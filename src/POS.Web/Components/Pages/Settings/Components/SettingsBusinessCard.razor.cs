using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages.Settings.Components;

public partial class SettingsBusinessCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public string Name { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> NameChanged { get; set; }
    [Parameter] public string? Phone { get; set; }
    [Parameter] public EventCallback<string?> PhoneChanged { get; set; }
    [Parameter] public string? TaxNumber { get; set; }
    [Parameter] public EventCallback<string?> TaxNumberChanged { get; set; }
    [Parameter] public string? Address { get; set; }
    [Parameter] public EventCallback<string?> AddressChanged { get; set; }
    [Parameter] public string? Prefix { get; set; }
    [Parameter] public EventCallback<string?> PrefixChanged { get; set; }
    [Parameter] public decimal Tax { get; set; }
    [Parameter] public EventCallback<decimal> TaxChanged { get; set; }
    [Parameter] public bool TaxEnabled { get; set; } = true;
    [Parameter] public EventCallback<bool> TaxEnabledChanged { get; set; }
    [Parameter] public bool ServiceChargeEnabled { get; set; }
    [Parameter] public EventCallback<bool> ServiceChargeEnabledChanged { get; set; }
    [Parameter] public decimal ServiceChargePercent { get; set; }
    [Parameter] public EventCallback<decimal> ServiceChargePercentChanged { get; set; }
    [Parameter] public string? Footer { get; set; }
    [Parameter] public EventCallback<string?> FooterChanged { get; set; }
    [Parameter] public string? Logo { get; set; }
    [Parameter] public string? LogoPreview { get; set; }
    [Parameter] public EventCallback<InputFileChangeEventArgs> OnUploadLogo { get; set; }
    [Parameter] public EventCallback OnRemoveLogo { get; set; }

    private Task OnTaxChanged(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), out var value) ? TaxChanged.InvokeAsync(value) : Task.CompletedTask;

    private Task OnServiceChargeChanged(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), out var value) ? ServiceChargePercentChanged.InvokeAsync(value) : Task.CompletedTask;
}
