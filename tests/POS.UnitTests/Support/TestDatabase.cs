using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using POS.Domain.Catalog;
using POS.Domain.Inventory;
using POS.Infrastructure.Persistence;

namespace POS.UnitTests.Support;

/// <summary>An isolated in-memory SQLite database with the real EF model and basic reference data.</summary>
public sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private TestDatabase(SqliteConnection connection, DbContextOptions<PosDbContext> options)
    {
        _connection = connection;
        Options = options;
    }

    public DbContextOptions<PosDbContext> Options { get; }

    public static async Task<TestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<PosDbContext>().UseSqlite(connection).Options;
        await using var db = new PosDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Categories.AddRange(Category.Create("مشروبات"), Category.Create("حلويات"));
        db.Units.Add(Unit.Create("قطعة", "قطعة"));
        db.Brands.Add(Brand.Create("ماركة"));
        db.Warehouses.AddRange(Warehouse.Create("الرئيسي", "main"), Warehouse.Create("الفرع", "br"));
        await db.SaveChangesAsync();

        return new TestDatabase(connection, options);
    }

    public PosDbContext CreateContext() => new(Options);

    public async ValueTask DisposeAsync() => await _connection.DisposeAsync();
}
