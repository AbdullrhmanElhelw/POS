using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace POS.Infrastructure.Persistence;

/// <summary>Used only by EF Core design-time tooling (migrations).</summary>
public sealed class PosDbContextFactory : IDesignTimeDbContextFactory<PosDbContext>
{
    public PosDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("POS_CONNECTION")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=PosDb;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<PosDbContext>().UseSqlServer(connectionString).Options;
        return new PosDbContext(options);
    }
}
