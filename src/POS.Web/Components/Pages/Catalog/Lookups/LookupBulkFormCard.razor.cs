using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;

namespace POS.Web.Components.Pages.Catalog.Lookups;

public partial class LookupBulkFormCard
{
    private readonly List<BulkRowItem> _rows = [new(), new(), new()];
    private bool _showPaste;
    private string _pasteText = string.Empty;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public LookupKind Kind { get; set; }
    [Parameter] public IReadOnlyList<LookupRow> ParentOptions { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public BulkLookupResult? LastResult { get; set; }
    [Parameter] public EventCallback<IReadOnlyList<BulkLookupEntry>> OnSubmit { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private int ValidRowCount => _rows.Count(r => !string.IsNullOrWhiteSpace(r.Name));

    private string PastePlaceholder => Kind switch
    {
        LookupKind.Unit => "قطعة, pcs\nكيلوجرام, kg",
        LookupKind.Category => "المشروبات\nمشروبات ساخنة, المشروبات",
        _ => "المراعي\nجهينة"
    };

    private void TogglePasteBox() => _showPaste = !_showPaste;

    private void AddRows(int count)
    {
        for (var i = 0; i < count; i++)
        {
            _rows.Add(new BulkRowItem());
        }
    }

    private void RemoveRow(int index)
    {
        if (_rows.Count > 1 && index >= 0 && index < _rows.Count)
        {
            _rows.RemoveAt(index);
        }
    }

    private void ApplyPaste()
    {
        if (string.IsNullOrWhiteSpace(_pasteText))
        {
            return;
        }

        var lines = _pasteText
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (lines.Length == 0)
        {
            return;
        }

        _rows.Clear();
        foreach (var line in lines)
        {
            var parts = line.Split([',', ';', '\t'], 2, StringSplitOptions.TrimEntries);
            var item = new BulkRowItem { Name = parts[0] };
            if (parts.Length > 1)
            {
                if (Kind == LookupKind.Unit)
                {
                    item.Symbol = parts[1];
                }
                else if (Kind == LookupKind.Category)
                {
                    var match = ParentOptions.FirstOrDefault(p => p.Name.Equals(parts[1], StringComparison.OrdinalIgnoreCase));
                    item.ParentId = match?.Id;
                }
            }

            _rows.Add(item);
        }

        _pasteText = string.Empty;
        _showPaste = false;
    }

    private async Task SubmitAsync()
    {
        var entries = new List<BulkLookupEntry>();
        for (var i = 0; i < _rows.Count; i++)
        {
            var row = _rows[i];
            if (string.IsNullOrWhiteSpace(row.Name))
            {
                continue;
            }

            entries.Add(new BulkLookupEntry(
                RowNumber: i + 1,
                Name: row.Name.Trim(),
                Symbol: Kind == LookupKind.Unit ? row.Symbol?.Trim() : null,
                ParentId: Kind == LookupKind.Category ? row.ParentId : null));
        }

        if (entries.Count == 0)
        {
            return;
        }

        await OnSubmit.InvokeAsync(entries);
    }

    private sealed class BulkRowItem
    {
        public Guid Key { get; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? Symbol { get; set; }
        public int? ParentId { get; set; }
    }
}
