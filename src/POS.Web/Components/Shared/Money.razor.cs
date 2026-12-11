using Microsoft.AspNetCore.Components;
using POS.Application.Modules.Settings;

namespace POS.Web.Components.Shared;

/// <summary>Shows an amount in the business currency (symbol, position and decimals come from the settings).</summary>
public partial class Money
{
    [Parameter]
    public decimal Value { get; set; }

    [Parameter]
    public string? Class { get; set; } = "tabular-nums";

    [Parameter]
    public bool ShowCode { get; set; }

    [Inject]
    private BusinessSettingsProvider Settings { get; set; } = default!;

    private CurrencyFormat Format { get; set; } = CurrencyFormat.Default;

    protected override async Task OnInitializedAsync() => Format = CurrencyFormat.From(await Settings.GetAsync(CancellationToken.None));
}
