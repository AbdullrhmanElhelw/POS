using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Inventory.Counts;

namespace POS.Web.Components.Pages.Inventory;

public partial class StockCountDetail
{
    private StockCountDetailDto? _detail;
    private readonly Dictionary<int, decimal?> _counted = [];
    private IReadOnlyList<string> _errors = [];
    private string _filterTerm = string.Empty;
    private bool _busy;
    private bool _confirmPost;

    private IReadOnlyList<StockCountLineDto> FilteredLines
    {
        get
        {
            if (_detail is null) return [];
            if (string.IsNullOrWhiteSpace(_filterTerm)) return _detail.Lines;
            var q = _filterTerm.Trim();
            return _detail.Lines.Where(l =>
                l.ProductName.Contains(q, StringComparison.OrdinalIgnoreCase)
                || l.Sku.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }

    private void QuickScanCountAsync(string term)
    {
        if (_detail is null) return;
        var q = term.Trim();
        var match = _detail.Lines.FirstOrDefault(l => string.Equals(l.Sku, q, StringComparison.OrdinalIgnoreCase))
            ?? _detail.Lines.FirstOrDefault(l => l.ProductName.Contains(q, StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            Toasts.Error(L["Pos.NoProducts"]);
            return;
        }

        _counted[match.ProductId] = (_counted.GetValueOrDefault(match.ProductId) ?? 0m) + 1m;
        Toasts.Success($"{match.ProductName}: {_counted[match.ProductId]:0.##}");
    }

    [Parameter]
    public int Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private decimal Surplus => _detail?.Lines.Select(Difference).Where(d => d > 0).Sum(d => d!.Value) ?? 0;

    private decimal Shortage => _detail?.Lines.Select(Difference).Where(d => d < 0).Sum(d => -d!.Value) ?? 0;

    protected override Task ParametersChangedAsync() => LoadAsync();

    private decimal? Difference(StockCountLineDto line)
    {
        if (_detail?.Count.Status == POS.Domain.Inventory.StockCountStatus.Posted)
        {
            // Posting compares with the live balance so movements made during the count aren't undone.
            // Show the actual adjustment that was posted, rather than the stale start-of-count variance.
            return line.PostedDifference;
        }

        return _counted.GetValueOrDefault(line.ProductId) - line.SystemQuantity;
    }

    private static string Format(decimal? value) => value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

    private void SetCounted(int productId, string? text) =>
        _counted[productId] = decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;

    private async Task SaveAsync()
    {
        _busy = true;
        var result = await Sender.Send(new SaveCountedQuantitiesCommand(Id, new Dictionary<int, decimal?>(_counted)));
        _busy = false;
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Common.Saved"]);
            await LoadAsync();
        }
    }

    private async Task PostAsync()
    {
        _confirmPost = false;
        _busy = true;
        var saved = await Sender.Send(new SaveCountedQuantitiesCommand(Id, new Dictionary<int, decimal?>(_counted)));
        var result = saved.IsSuccess ? await Sender.Send(new PostStockCountCommand(Id)) : saved;
        _busy = false;
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Counts.Posted"]);
            await LoadAsync();
        }
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new GetStockCountQuery(Id));
        _errors = result.Errors;
        _detail = result.Value;
        _counted.Clear();
        foreach (var line in _detail?.Lines ?? [])
        {
            _counted[line.ProductId] = line.CountedQuantity;
        }
    }
}
