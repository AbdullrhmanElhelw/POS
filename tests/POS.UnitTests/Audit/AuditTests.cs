using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using POS.Domain.Audit;
using POS.Domain.Catalog;
using POS.Infrastructure.Persistence;
using POS.UnitTests.Support;

namespace POS.UnitTests.Audit;

public class AuditTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private DbContextOptions<PosDbContext> _options = null!;
    private FakeCurrentUser _user = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        await _connection.OpenAsync();
        _user = new FakeCurrentUser([]) { UserId = Guid.NewGuid() };
        _options = new DbContextOptionsBuilder<PosDbContext>().UseSqlite(_connection).AddInterceptors(new AuditSaveChangesInterceptor(_user)).Options;
        await using var db = new PosDbContext(_options);
        await db.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync() => await _connection.DisposeAsync();

    [Fact]
    public async Task Creating_and_changing_an_entity_is_recorded_with_the_user()
    {
        await using var db = new PosDbContext(_options);
        var category = Category.Create("مشروبات");
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        category.Rename("عصائر");
        await db.SaveChangesAsync();

        var logs = await db.AuditLogs.OrderBy(a => a.Id).ToListAsync();

        Assert.Equal([AuditAction.Created, AuditAction.Updated], logs.Select(l => l.Action));
        Assert.All(logs, l => Assert.Equal(category.Id, l.EntityId));
        Assert.All(logs, l => Assert.Equal(_user.UserId, l.UserId));
        Assert.Contains("Name", logs[1].Changes);
    }

    [Fact]
    public async Task Audit_entries_are_not_audited_themselves()
    {
        await using var db = new PosDbContext(_options);
        db.Categories.Add(Category.Create("أ"));
        await db.SaveChangesAsync();

        Assert.DoesNotContain(await db.AuditLogs.ToListAsync(), l => l.EntityType == nameof(AuditLog));
    }
}
