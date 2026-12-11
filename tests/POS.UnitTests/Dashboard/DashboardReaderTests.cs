using POS.Infrastructure.Dashboard;
using POS.UnitTests.Support;

namespace POS.UnitTests.Dashboard;

public sealed class DashboardReaderTests
{
    [Fact]
    public async Task Stops_database_reads_when_the_page_lifetime_is_cancelled()
    {
        await using var app = await TestApp.CreateAsync();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var reader = new DashboardReader(app.Db);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => reader.GetSummaryAsync(DateTime.UtcNow.Date, cancellation.Token));
    }
}
