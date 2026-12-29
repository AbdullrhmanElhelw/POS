using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Inventory.Counts;

namespace POS.Web.Components.Pages.Inventory.Components;

public partial class StockCountLinesTable
{
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<StockCountLineDto> Lines { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyDictionary<int, decimal?> Counted { get; set; } = new Dictionary<int, decimal?>();
    [Parameter] public bool Posted { get; set; }
    [Parameter, EditorRequired] public Func<StockCountLineDto, decimal?> GetDifference { get; set; } = default!;
    [Parameter] public EventCallback<(int ProductId, string? Value)> OnCountChanged { get; set; }

    private static string Format(decimal? value) => value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
}
