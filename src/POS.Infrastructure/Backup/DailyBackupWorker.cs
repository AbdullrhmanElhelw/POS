using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using POS.Application.Modules.Backup;
using POS.Application.Modules.Settings;

namespace POS.Infrastructure.Backup;

/// <summary>
/// Runs one automatic backup a day. The on/off switch and the hour come from the business settings screen;
/// the "Backup:AutomaticEnabled" configuration value is a master switch that turns the feature off completely.
/// </summary>
public sealed class DailyBackupWorker(IServiceScopeFactory scopes, IOptions<BackupOptions> options, ILogger<DailyBackupWorker> logger)
    : BackgroundService
{
    private static readonly TimeSpan CheckEvery = TimeSpan.FromMinutes(5);

    private DateOnly? _lastRun;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.AutomaticEnabled)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(CheckEvery, stoppingToken);
            try
            {
                await RunIfDueAsync(DateTime.Now, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Automatic backup check failed");
            }
        }
    }

    private async Task RunIfDueAsync(DateTime now, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(now);
        if (_lastRun == today)
        {
            return;
        }

        using var scope = scopes.CreateScope();
        var settings = await scope.ServiceProvider.GetRequiredService<IBusinessSettingsRepository>().FindAsync(cancellationToken);
        var enabled = settings?.BackupAutomatic ?? true;
        var hour = settings?.BackupHour ?? Math.Clamp(options.Value.DailyAtHour, 0, 23);
        if (!enabled || now.Hour < hour)
        {
            return;
        }

        _lastRun = today;
        var result = await scope.ServiceProvider.GetRequiredService<IBackupService>().CreateBackupAsync(cancellationToken);
        if (!result.IsSuccess)
        {
            logger.LogWarning("Automatic backup did not complete: {Errors}", string.Join(", ", result.Errors));
        }
    }
}
