using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Settings.Components;

public partial class SettingsCurrencyRulesCard
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public string CurrencyCode { get; set; } = "EGP";
    [Parameter] public EventCallback<string> CurrencyCodeChanged { get; set; }
    [Parameter] public string? Currency { get; set; }
    [Parameter] public EventCallback<string?> CurrencyChanged { get; set; }
    [Parameter] public bool SymbolBefore { get; set; }
    [Parameter] public EventCallback<bool> SymbolBeforeChanged { get; set; }
    [Parameter] public int Decimals { get; set; } = 2;
    [Parameter] public EventCallback<int> DecimalsChanged { get; set; }
    [Parameter] public string PreviewMoney { get; set; } = string.Empty;
    [Parameter] public decimal MaxDiscount { get; set; } = 100m;
    [Parameter] public EventCallback<decimal> MaxDiscountChanged { get; set; }
    [Parameter] public bool AllowNegative { get; set; }
    [Parameter] public EventCallback<bool> AllowNegativeChanged { get; set; }
    [Parameter] public bool ExpenseApproval { get; set; }
    [Parameter] public EventCallback<bool> ExpenseApprovalChanged { get; set; }
    [Parameter] public WorkMode WorkMode { get; set; } = WorkMode.Shifts;
    [Parameter] public EventCallback<WorkMode> WorkModeChanged { get; set; }
    [Parameter] public POS.Domain.Catalog.PriceTier ActivePriceTier { get; set; } = POS.Domain.Catalog.PriceTier.Tier1;
    [Parameter] public EventCallback<POS.Domain.Catalog.PriceTier> ActivePriceTierChanged { get; set; }

    private Task OnWorkModeChanged(ChangeEventArgs e) =>
        Enum.TryParse<WorkMode>(e.Value?.ToString(), out var mode) ? WorkModeChanged.InvokeAsync(mode) : Task.CompletedTask;

    private Task OnPriceTierChanged(ChangeEventArgs e) =>
        Enum.TryParse<POS.Domain.Catalog.PriceTier>(e.Value?.ToString(), out var tier) ? ActivePriceTierChanged.InvokeAsync(tier) : Task.CompletedTask;

    private Task OnPositionChanged(ChangeEventArgs e) =>
        SymbolBeforeChanged.InvokeAsync(e.Value?.ToString() == "before");

    private Task OnDecimalsChanged(ChangeEventArgs e) =>
        int.TryParse(e.Value?.ToString(), out var d) ? DecimalsChanged.InvokeAsync(d) : Task.CompletedTask;

    private Task OnMaxDiscountChanged(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), out var m) ? MaxDiscountChanged.InvokeAsync(m) : Task.CompletedTask;
}
