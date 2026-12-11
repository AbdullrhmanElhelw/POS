using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests.Settings;

public class BusinessSettingsTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Defaults_are_returned_before_anything_is_saved()
    {
        var settings = (await _app.Sender.Send(new GetBusinessSettingsQuery())).Value!;

        Assert.Equal(0, settings.TaxRatePercent);
        Assert.False(string.IsNullOrWhiteSpace(settings.BusinessName));
    }

    [Fact]
    public async Task Saved_settings_are_read_back_even_after_caching()
    {
        await _app.Sender.Send(new GetBusinessSettingsQuery());
        await _app.Sender.Send(new UpdateBusinessSettingsCommand("متجر النور", 14, "شكراً"));
        var settings = (await _app.Sender.Send(new GetBusinessSettingsQuery())).Value!;

        Assert.Equal("متجر النور", settings.BusinessName);
        Assert.Equal(14, settings.TaxRatePercent);
        Assert.Equal("شكراً", settings.ReceiptFooter);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task The_tax_rate_must_be_between_zero_and_one_hundred(decimal rate)
    {
        var result = await _app.Sender.Send(new UpdateBusinessSettingsCommand("متجر", rate, null));

        Assert.Contains(SettingsErrors.TaxRateInvalid, result.Errors);
    }

    [Fact]
    public async Task Only_users_with_the_permission_can_change_settings()
    {
        _app.User.Permissions = [];
        var result = await _app.Sender.Send(new UpdateBusinessSettingsCommand("متجر", 5, null));

        Assert.False(result.IsSuccess);
    }
}
