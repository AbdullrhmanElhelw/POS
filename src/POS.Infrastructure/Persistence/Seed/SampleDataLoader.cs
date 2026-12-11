using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Abstractions;

namespace POS.Infrastructure.Persistence.Seed;

public sealed class SampleDataLoader(PosDbContext db) : ISampleDataLoader
{
    public async Task<bool> LoadAsync(CancellationToken cancellationToken)
    {
        if (await db.Products.AnyAsync(cancellationToken))
        {
            return false;
        }

        await SampleDataSeeder.SeedAsync(db, cancellationToken);
        return true;
    }
}
