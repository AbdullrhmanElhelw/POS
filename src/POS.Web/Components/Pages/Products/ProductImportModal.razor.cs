using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Catalog.Products.Import;
using POS.Web.Import;

namespace POS.Web.Components.Pages.Products;

public partial class ProductImportModal
{
    private const long MaxFileBytes = 5 * 1024 * 1024;

    private IReadOnlyList<ProductImportRow> _rows = [];
    private ProductImportResult? _result;
    private IReadOnlyList<string> _errors = [];
    private bool _busy;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public EventCallback OnImported { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private async Task PreviewAsync(InputFileChangeEventArgs args)
    {
        _errors = [];
        _result = null;
        _busy = true;
        try
        {
            await using var stream = args.File.OpenReadStream(MaxFileBytes);
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer);
            buffer.Position = 0;
            _rows = ProductImportReader.Read(buffer, args.File.Name);
            await RunAsync(commit: false);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException)
        {
            _errors = ["Import.Unreadable"];
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task CommitAsync()
    {
        if (_busy || _rows.Count == 0 || _result is not { Committed: false, ReadyCount: > 0 })
        {
            return;
        }

        _busy = true;
        try
        {
            await RunAsync(commit: true);
            if (_result is { Committed: true })
            {
                await OnImported.InvokeAsync();
            }
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task RunAsync(bool commit)
    {
        var result = await Sender.Send(new ImportProductsCommand(_rows, commit));
        _errors = result.Errors;
        _result = result.Value;
    }
}
