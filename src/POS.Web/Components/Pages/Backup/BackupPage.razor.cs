using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Backup;
using POS.Application.Modules.Settings.Commands.UpdateBackupSchedule;

namespace POS.Web.Components.Pages.Backup;

public partial class BackupPage
{
    private BackupStatusDto? _status;
    private IReadOnlyList<string> _errors = [];
    private bool _busy;
    private bool _auto = true;
    private int _hour = 2;
    private string? _restoreTarget;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private async Task BackupNowAsync()
    {
        if (_busy)
        {
            return;
        }

        _busy = true;
        _errors = [];
        try
        {
            var result = await Sender.Send(new CreateBackupCommand());
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Backup.Done"]);
            }
            else
            {
                Toasts.Error(string.Join(" ", result.Errors.Select(e => L[e].Value)));
            }

            await LoadAsync();
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task ConfirmRestoreAsync()
    {
        var target = _restoreTarget;
        _restoreTarget = null;
        if (string.IsNullOrWhiteSpace(target) || _busy)
        {
            return;
        }

        _busy = true;
        _errors = [];
        try
        {
            var result = await Sender.Send(new RestoreBackupCommand(target));
            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Backup.Restored"]);
                await LoadAsync();
            }
            else
            {
                Toasts.Error(string.Join(" ", result.Errors.Select(e => L[e].Value)));
            }
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task SaveScheduleAsync()
    {
        var result = await Sender.Send(new UpdateBackupScheduleCommand(_auto, _hour));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Settings.Saved"]);
        }
    }

    private async Task LoadAsync()
    {
        var settings = (await Sender.Send(new POS.Application.Modules.Settings.Queries.GetBusinessSettings.GetBusinessSettingsQuery())).Value;
        if (settings is not null)
        {
            _auto = settings.BackupAutomatic;
            _hour = settings.BackupHour;
        }

        var result = await Sender.Send(new GetBackupStatusQuery());
        _errors = _errors.Count > 0 ? _errors : result.Errors;
        _status = result.IsSuccess ? result.Value : null;
    }

    private static string FormatSize(long bytes) => bytes switch
    {
        >= 1_073_741_824 => $"{bytes / 1_073_741_824d:0.##} GB",
        >= 1_048_576 => $"{bytes / 1_048_576d:0.##} MB",
        _ => $"{Math.Max(1, bytes / 1024)} KB",
    };
}
