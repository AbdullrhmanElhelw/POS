using POS.Application.Modules.Identity.Users.Commands.ChangeMyPassword;
using POS.UnitTests.Support;

namespace POS.UnitTests.Identity;

public class ChangeMyPasswordTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Requires_both_passwords()
    {
        var result = await _app.Sender.Send(new ChangeMyPasswordCommand("", ""));

        Assert.False(result.IsSuccess);
        Assert.Equal(2, result.Errors.Count);
    }
}
