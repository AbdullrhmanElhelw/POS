using Microsoft.EntityFrameworkCore;
using POS.Domain.Cash;
using POS.Domain.Catalog;
using POS.Domain.Customers;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;

namespace POS.Infrastructure.Persistence.Seed;

/// <summary>
/// Optional demo data (categories, products with stock, a customer, a supplier and a register) so a new
/// installation can be tried straight away. Runs only when switched on and only on an empty catalogue.
/// </summary>
public static class SampleDataSeeder
{
    public static async Task SeedAsync(PosDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var general = await db.Categories.OrderBy(c => c.Id).FirstAsync(cancellationToken);
        var unit = await db.Units.OrderBy(u => u.Id).FirstAsync(cancellationToken);
        var warehouse = await db.Warehouses.OrderBy(w => w.Id).FirstAsync(cancellationToken);

        var groceries = Category.Create("بقالة");
        var drinks = Category.Create("مشروبات");
        db.Categories.AddRange(groceries, drinks);
        await db.SaveChangesAsync(cancellationToken);

        var hot = Category.Create("مشروبات ساخنة", drinks.Id);
        var rice = Category.Create("أرز ومكرونة", groceries.Id);
        db.Categories.AddRange(hot, rice);
        db.Brands.Add(Brand.Create("ماركة تجريبية"));
        await db.SaveChangesAsync(cancellationToken);

        var samples = new (string Name, string Sku, string Barcode, int CategoryId, decimal Cost, decimal Price, decimal Qty)[]
        {
            ("شاي 100 كيس", "DEMO-001", "6220000000011", hot.Id, 35m, 45m, 50m),
            ("قهوة تركي 250جم", "DEMO-002", "6220000000028", hot.Id, 18m, 25m, 40m),
            ("أرز 1 كجم", "DEMO-003", "6220000000035", rice.Id, 28m, 36m, 80m),
            ("مكرونة 400 جم", "DEMO-004", "6220000000042", rice.Id, 9m, 14m, 120m),
            ("سكر 1 كجم", "DEMO-005", "6220000000059", groceries.Id, 21m, 28m, 60m),
            ("مياه معدنية", "DEMO-006", "6220000000066", drinks.Id, 3m, 5m, 200m),
        };

        foreach (var s in samples)
        {
            var product = Product.Create(s.Name, s.Sku, s.Barcode, null, s.CategoryId, null, unit.Id, s.Cost, s.Price, 10m);
            db.Products.Add(product);
            await db.SaveChangesAsync(cancellationToken);

            var balance = StockBalance.Open(product.Id, warehouse.Id);
            db.StockBalances.Add(balance);
            db.StockMovements.Add(balance.Apply(StockMovementType.OpeningBalance, s.Qty, true, "DEMO", null, null));
        }

        _ = general;
        db.Customers.Add(Customer.Create("عميل تجريبي", "01000000000", null, null, null, null, 1000m));
        db.Suppliers.Add(Supplier.Create("مورد تجريبي", "01000000001", null, null, null));
        if (!await db.CashRegisters.AnyAsync(cancellationToken))
        {
            db.CashRegisters.Add(CashRegister.Create("الصندوق الرئيسي"));
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
