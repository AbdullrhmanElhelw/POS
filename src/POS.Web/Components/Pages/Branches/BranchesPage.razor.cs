using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using POS.Application.Modules.Branches;
using POS.Application.Modules.Branches.Commands.SaveBranch;
using POS.Application.Modules.Branches.Commands.UpdateHqSyncConfig;
using POS.Application.Modules.Branches.Sync;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Catalog;
using POS.Domain.Settings;

namespace POS.Web.Components.Pages.Branches;

public partial class BranchesPage
{
    [Inject] private IBranchesSyncService BranchesService { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;

    private IReadOnlyList<BranchDto> _branches = [];
    private IReadOnlyList<string> _errors = [];

    private SystemNodeRole _nodeRole = SystemNodeRole.Standalone;
    private string? _hqUrl;
    private string? _branchCode;
    private string? _branchSyncKey;
    private string? _branchDisplayName;
    private PriceTier _activePriceTier = PriceTier.Tier1;
    private DateTime? _lastSyncedAtUtc;

    private bool _modalOpen;
    private int? _editBranchId;
    private string _bName = string.Empty;
    private string _bCode = string.Empty;
    private PriceTier _bPriceTier = PriceTier.Tier1;
    private bool _bIsActive = true;

    private BranchDto? _deleteTarget;
    private BranchPullSummaryDto? _lastSummary;
    private bool _saving;
    private bool _pulling;

    private string HqBaseUrl => Navigation.BaseUri.TrimEnd('/');

    protected override Task InitializeAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        var settings = (await Sender.Send(new GetBusinessSettingsQuery())).Value;
        if (settings is not null)
        {
            _nodeRole = settings.NodeRole;
            _hqUrl = settings.HqUrl;
            _branchCode = settings.BranchCode;
            _branchSyncKey = settings.BranchSyncKey;
            _branchDisplayName = settings.BranchDisplayName;
            _activePriceTier = settings.ActivePriceTier;
            _lastSyncedAtUtc = settings.LastHqSyncAtUtc;
        }

        _branches = await BranchesService.GetBranchesAsync();
    }

    private async Task SelectNodeRoleAsync(SystemNodeRole role)
    {
        _nodeRole = role;
        _errors = [];

        if (role == SystemNodeRole.Branch)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new UpdateHqSyncConfigCommand(role, _hqUrl, null, null));
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                await LoadAsync();
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task SaveBranchSyncConfigAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new UpdateHqSyncConfigCommand(SystemNodeRole.Branch, _hqUrl, _branchCode, _branchSyncKey));
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                await LoadAsync();
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task PullFromHqAsync()
    {
        if (_pulling)
        {
            return;
        }

        _pulling = true;
        _errors = [];
        try
        {
            var saveConfig = await Sender.Send(new UpdateHqSyncConfigCommand(SystemNodeRole.Branch, _hqUrl, _branchCode, _branchSyncKey));
            if (!saveConfig.IsSuccess)
            {
                _errors = saveConfig.Errors;
                return;
            }

            var result = await BranchesService.PullFromHqAsync();
            _errors = result.Errors;
            if (result.IsSuccess && result.Value is not null)
            {
                _lastSummary = result.Value;
                Toasts.Success(L["Branches.PullSuccess"]);
                await LoadAsync();
            }
        }
        finally
        {
            _pulling = false;
        }
    }

    private void OpenNewBranch()
    {
        _editBranchId = null;
        _bName = string.Empty;
        _bCode = $"BR-{_branches.Count + 1:00}";
        _bPriceTier = PriceTier.Tier1;
        _bIsActive = true;
        _errors = [];
        _modalOpen = true;
    }

    private void OpenEditBranch(BranchDto branch)
    {
        _editBranchId = branch.Id;
        _bName = branch.Name;
        _bCode = branch.Code;
        _bPriceTier = branch.PriceTier;
        _bIsActive = branch.IsActive;
        _errors = [];
        _modalOpen = true;
    }

    private async Task SaveBranchAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(new SaveBranchCommand(_editBranchId, _bName, _bCode, _bPriceTier, _bIsActive));
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                _modalOpen = false;
                Toasts.Success(L["Common.Saved"]);
                await LoadAsync();
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private void AskDeleteBranch(BranchDto branch) => _deleteTarget = branch;

    private async Task ConfirmDeleteBranchAsync()
    {
        if (_deleteTarget is null || _saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await BranchesService.DeleteBranchAsync(_deleteTarget.Id);
            _errors = result.Errors;
            _deleteTarget = null;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                await LoadAsync();
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task RegenerateKeyAsync(BranchDto branch)
    {
        var result = await BranchesService.RegenerateSyncKeyAsync(branch.Id);
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Branches.KeyRegenerated"]);
            await LoadAsync();
        }
    }

    private async Task CopyTextAsync(string value)
    {
        try
        {
            await Js.InvokeVoidAsync("navigator.clipboard.writeText", value);
            Toasts.Success(L["Common.Copied"]);
        }
        catch (JSException)
        {
            // Clipboard API may be unavailable on non-HTTPS origins; ignore silently.
        }
    }
}
