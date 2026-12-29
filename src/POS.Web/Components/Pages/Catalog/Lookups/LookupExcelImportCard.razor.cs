using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Web.Import;

namespace POS.Web.Components.Pages.Catalog.Lookups;

public partial class LookupExcelImportCard
{
    private const long MaxFileBytes = 5 * 1024 * 1024;

    private IReadOnlyList<BulkLookupEntry> _entries = [];
    private string? _fileName;
    private string? _localError;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public LookupKind Kind { get; set; }
    [Parameter] public bool Busy { get; set; }
    [Parameter] public BulkLookupResult? Result { get; set; }
    [Parameter] public EventCallback<IReadOnlyList<BulkLookupEntry>> OnPreview { get; set; }
    [Parameter] public EventCallback<IReadOnlyList<BulkLookupEntry>> OnCommit { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private async Task HandleFileSelectedAsync(InputFileChangeEventArgs args)
    {
        _localError = null;
        _fileName = args.File.Name;
        try
        {
            await using var stream = args.File.OpenReadStream(MaxFileBytes);
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer);
            buffer.Position = 0;

            _entries = LookupImportReader.Read(buffer, args.File.Name, Kind);
            if (_entries.Count == 0)
            {
                _localError = "Lookups.Excel.EmptyFile";
                return;
            }

            await OnPreview.InvokeAsync(_entries);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException)
        {
            _localError = "Import.Unreadable";
        }
    }

    private Task CommitAsync() =>
        _entries.Count > 0 ? OnCommit.InvokeAsync(_entries) : Task.CompletedTask;
}
