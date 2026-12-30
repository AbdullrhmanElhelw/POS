using Microsoft.EntityFrameworkCore;
using POS.Domain.Branches;
using POS.Domain.Catalog;
using POS.Domain.Inventory;

namespace POS.Infrastructure.Persistence.Seed;

/// <summary>Inserts the minimum reference data a fresh installation needs. Safe to run repeatedly.</summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(PosDbContext db, CancellationToken cancellationToken = default)
    {
        if (!await db.Units.AnyAsync(cancellationToken))
        {
            db.Units.AddRange(
                Unit.Create("قطعة", "قطعة"),
                Unit.Create("كيلوجرام", "كجم"),
                Unit.Create("لتر", "لتر"),
                Unit.Create("علبة", "علبة"),
                Unit.Create("كرتونة", "كرتونة"));
        }

        if (!await db.Categories.AnyAsync(cancellationToken))
        {
            db.Categories.Add(Category.Create("عام"));
        }

        if (!await db.Warehouses.AnyAsync(cancellationToken))
        {
            db.Warehouses.Add(Warehouse.Create("المخزن الرئيسي", "MAIN"));
        }

        if (!await db.Branches.AnyAsync(cancellationToken))
        {
            db.Branches.Add(Branch.Create("الفرع الرئيسي", "BR-01", PriceTier.Tier1, isActive: true));
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
