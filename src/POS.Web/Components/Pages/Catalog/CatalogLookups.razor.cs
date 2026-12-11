using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Catalog;

public partial class CatalogLookups
{
    private static readonly LookupKind[] Kinds = [LookupKind.Category, LookupKind.Brand, LookupKind.Unit];

    private readonly LookupFormModel _model = new();
    private IReadOnlyList<LookupRow>? _rows;
    private IReadOnlyList<string> _errors = [];
    private LookupKind _kind = LookupKind.Category;
    private LookupRow? _deleteTarget;
    private bool _saving;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private string TabClass(LookupKind kind) => kind == _kind
        ? "-mb-px border-b-2 border-brand-600 px-4 py-2 text-sm font-semibold text-brand-700"
        : "px-4 py-2 text-sm font-medium text-slate-500 hover:text-slate-800";

    private async Task SelectKindAsync(LookupKind kind)
    {
        _kind = kind;
        CancelEdit();
        await LoadAsync();
    }

    private void StartEdit(LookupRow row)
    {
        _model.Id = row.Id;
        _model.Name = row.Name;
        _model.Symbol = row.Symbol ?? string.Empty;
        _model.ParentId = row.ParentId;
    }

    private void CancelEdit()
    {
        _model.Id = null;
        _model.Name = string.Empty;
        _model.Symbol = string.Empty;
        _model.ParentId = null;
        _errors = [];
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
            CancelEdit();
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
        _errors = result.Errors;
        _rows = result.IsSuccess ? result.Value : [];
    }
}
