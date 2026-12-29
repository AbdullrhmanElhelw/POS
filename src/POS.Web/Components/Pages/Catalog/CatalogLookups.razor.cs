using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Web.Components.Pages.Catalog.Lookups;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Catalog;

public partial class CatalogLookups
{
    private static readonly LookupKind[] Kinds = [LookupKind.Category, LookupKind.Brand, LookupKind.Unit];

    private readonly LookupFormModel _model = new();
    private IReadOnlyList<LookupRow>? _rows;
    private IReadOnlyList<string> _errors = [];
    private LookupKind _kind = LookupKind.Category;
    private LookupFormMode _formMode = LookupFormMode.None;
    private string _searchTerm = string.Empty;
    private LookupRow? _deleteTarget;
    private BulkLookupResult? _bulkResult;
    private BulkLookupResult? _excelResult;
    private bool _saving;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private IReadOnlyList<LookupRow> ParentOptions =>
        _rows?.Where(r => r.ParentId is null && r.Id != _model.Id).ToList() ?? [];

    private IReadOnlyList<LookupRow> FilteredRows
    {
        get
        {
            if (_rows is null) return [];
            if (string.IsNullOrWhiteSpace(_searchTerm)) return _rows;
            var q = _searchTerm.Trim();
            return _rows.Where(r =>
                r.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                || (r.ParentName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)
                || (r.Symbol?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        }
    }

    protected override Task InitializeAsync() => LoadAsync();

    private async Task SelectKindAsync(LookupKind kind)
    {
        _kind = kind;
        _searchTerm = string.Empty;
        CloseForms();
        await LoadAsync();
    }

    private void ToggleFormMode(LookupFormMode mode)
    {
        if (_formMode == mode && (_formMode != LookupFormMode.Single || _model.Id is null))
        {
            CloseForms();
            return;
        }

        CloseForms();
        _formMode = mode;
    }

    private void StartEdit(LookupRow row)
    {
        _model.Id = row.Id;
        _model.Name = row.Name;
        _model.Symbol = row.Symbol ?? string.Empty;
        _model.ParentId = row.ParentId;
        _bulkResult = null;
        _excelResult = null;
        _errors = [];
        _formMode = LookupFormMode.Single;
    }

    private void CloseForms()
    {
        _model.Id = null;
        _model.Name = string.Empty;
        _model.Symbol = string.Empty;
        _model.ParentId = null;
        _bulkResult = null;
        _excelResult = null;
        _errors = [];
        _formMode = LookupFormMode.None;
    }

    private async Task SaveAsync()
    {
        _saving = true;
        var result = await Sender.Send(new SaveLookupCommand(_kind, _model.Id, _model.Name, _model.Symbol, _model.ParentId));
        _saving = false;
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Common.Saved"]);
            CloseForms();
            await LoadAsync();
        }
    }

    private async Task SaveBulkAsync(IReadOnlyList<BulkLookupEntry> entries)
    {
        _saving = true;
        _errors = [];
        var result = await Sender.Send(new BulkSaveLookupsCommand(_kind, entries, Commit: true));
        _saving = false;
        _errors = result.Errors;
        _bulkResult = result.Value;
        if (result.IsSuccess && result.Value is { ReadyCount: > 0 })
        {
            Toasts.Success(L["Common.Saved"]);
            await LoadAsync();
            if (result.Value.SkippedCount == 0 && result.Value.InvalidCount == 0)
            {
                CloseForms();
            }
        }
    }

    private Task PreviewExcelAsync(IReadOnlyList<BulkLookupEntry> entries) =>
        RunExcelAsync(entries, commit: false);

    private Task CommitExcelAsync(IReadOnlyList<BulkLookupEntry> entries) =>
        RunExcelAsync(entries, commit: true);

    private async Task RunExcelAsync(IReadOnlyList<BulkLookupEntry> entries, bool commit)
    {
        _saving = true;
        _errors = [];
        var result = await Sender.Send(new BulkSaveLookupsCommand(_kind, entries, Commit: commit));
        _saving = false;
        _errors = result.Errors;
        _excelResult = result.Value;
        if (commit && result.IsSuccess && result.Value is { Committed: true })
        {
            Toasts.Success(L["Common.Saved"]);
            await LoadAsync();
        }
    }

    private void AskDelete(LookupRow row) => _deleteTarget = row;

    private void CancelDelete() => _deleteTarget = null;

    private async Task ConfirmDeleteAsync()
    {
        var target = _deleteTarget;
        _deleteTarget = null;
        if (target is null)
        {
            return;
        }

        var result = await Sender.Send(new DeleteLookupCommand(_kind, target.Id));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Lookups.Deleted"]);
            await LoadAsync();
        }
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new ListLookupsQuery(_kind));
        _rows = result.Value;
        _errors = result.Errors;
    }
}
