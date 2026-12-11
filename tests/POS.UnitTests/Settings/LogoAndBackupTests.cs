using POS.Application.Modules.Settings.Commands.SetBusinessLogo;
using POS.Application.Modules.Settings.Commands.UpdateBackupSchedule;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Catalog;
using POS.Domain.Identity;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests.Settings;

public class LogoAndBackupTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Logo_is_stored_and_can_be_removed()
    {
        var set = await _app.Sender.Send(new SetBusinessLogoCommand([1, 2, 3], "image/png"));
        var withLogo = (await _app.Sender.Send(new GetBusinessSettingsQuery())).Value!;
        var removed = await _app.Sender.Send(new SetBusinessLogoCommand(null, null));
        var without = (await _app.Sender.Send(new GetBusinessSettingsQuery())).Value!;

        Assert.True(set.IsSuccess);
        Assert.EndsWith(".png", withLogo.LogoFileName);
        Assert.True(removed.IsSuccess);
        Assert.Null(without.LogoFileName);
    }

    [Fact]
    public async Task Logo_rejects_wrong_type_and_oversize_files()
    {
        var wrongType = await _app.Sender.Send(new SetBusinessLogoCommand([1], "application/pdf"));
        var tooBig = await _app.Sender.Send(new SetBusinessLogoCommand(new byte[2 * 1024 * 1024 + 1], "image/png"));

        Assert.Contains(CatalogErrors.ImageInvalid, wrongType.Errors);
        Assert.Contains(CatalogErrors.ImageTooLarge, tooBig.Errors);
    }

    [Fact]
    public async Task Backup_schedule_is_saved_and_validated()
    {
        var ok = await _app.Sender.Send(new UpdateBackupScheduleCommand(false, 23));
        var bad = await _app.Sender.Send(new UpdateBackupScheduleCommand(true, 24));
        var settings = (await _app.Sender.Send(new GetBusinessSettingsQuery())).Value!;

        Assert.True(ok.IsSuccess);
        Assert.Contains(SettingsErrors.BackupHourInvalid, bad.Errors);
        Assert.False(settings.BackupAutomatic);
        Assert.Equal(23, settings.BackupHour);
    }

    [Fact]
    public async Task Logo_and_schedule_need_the_settings_permission()
    {
        _app.User.Permissions = Permissions.All.Where(p => p != Permissions.SettingsManage).ToArray();

        var logo = await _app.Sender.Send(new SetBusinessLogoCommand([1], "image/png"));
        var schedule = await _app.Sender.Send(new UpdateBackupScheduleCommand(true, 3));

        Assert.False(logo.IsSuccess);
        Assert.False(schedule.IsSuccess);
    }
}
