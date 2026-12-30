using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Catalog.Products.Commands.DeleteProduct;
using POS.Application.Modules.Customers.Customers.Commands.DeleteCustomer;
using POS.Application.Modules.Purchasing.Suppliers.Commands.DeleteSupplier;
using POS.Domain.Catalog;
using POS.Domain.Customers;
using POS.Domain.Delivery;
using POS.Domain.Purchasing;
using POS.Infrastructure.Persistence.Seed;
using POS.Infrastructure.Sales;
using POS.UnitTests.Support;

namespace POS.UnitTests;

public sealed class MasterRecordDeleteTests
{
    [Fact]
    public async Task DeleteProduct_removes_unused_product_and_blocks_recipe_referenced_product()
    {
        await using var app = await TestApp.CreateAsync();
        await DatabaseSeeder.SeedAsync(app.Db);

        var catId = await app.Db.Categories.Select(c => c.Id).FirstAsync();
        var unitId = await app.Db.Units.Select(u => u.Id).FirstAsync();

        var unused = Product.Create("DEL-1", "Unused Product", null, null, catId, null, unitId, 10m, 20m, 0m);
        var ingredient = Product.Create("DEL-ING", "Ingredient", null, null, catId, null, unitId, 5m, 10m, 0m);
        var meal = Product.Create("DEL-MEAL", "Meal", null, null, catId, null, unitId, 15m, 30m, 0m);
        app.Db.Products.AddRange(unused, ingredient, meal);
        await app.Db.SaveChangesAsync();

        app.Db.ProductRecipeItems.Add(ProductRecipeItem.Create(meal.Id, ingredient.Id, 2m));
        await app.Db.SaveChangesAsync();

        var ok = await app.Sender.Send(new DeleteProductCommand(unused.Id));
        Assert.True(ok.IsSuccess);
        Assert.Null(await app.Db.Products.FindAsync(unused.Id));

        var blocked = await app.Sender.Send(new DeleteProductCommand(ingredient.Id));
        Assert.False(blocked.IsSuccess);
        Assert.Contains(CatalogErrors.ProductInUse, blocked.Errors);
    }

    [Fact]
    public async Task DeleteCustomer_removes_unused_and_blocks_customer_with_ledger_entry()
    {
        await using var app = await TestApp.CreateAsync();

        var unused = Customer.Create("عميل للحذف", "01000000001", null, null, null, null, 0m);
        var active = Customer.Create("عميل بحركة", "01000000002", null, null, null, null, 0m);
        app.Db.Customers.AddRange(unused, active);
        await app.Db.SaveChangesAsync();

        app.Db.CustomerLedgerEntries.Add(CustomerLedgerEntry.Payment(active.Id, 50m, "PAY-1", null, null));
        await app.Db.SaveChangesAsync();

        var ok = await app.Sender.Send(new DeleteCustomerCommand(unused.Id));
        Assert.True(ok.IsSuccess);
        Assert.Null(await app.Db.Customers.FindAsync(unused.Id));

        var blocked = await app.Sender.Send(new DeleteCustomerCommand(active.Id));
        Assert.False(blocked.IsSuccess);
        Assert.Contains(CustomerErrors.CustomerInUse, blocked.Errors);
    }

    [Fact]
    public async Task DeleteSupplier_removes_unused_supplier()
    {
        await using var app = await TestApp.CreateAsync();

        var supplier = Supplier.Create("مورد للحذف", "01100000001", null, null, null);
        app.Db.Suppliers.Add(supplier);
        await app.Db.SaveChangesAsync();

        var ok = await app.Sender.Send(new DeleteSupplierCommand(supplier.Id));
        Assert.True(ok.IsSuccess);
        Assert.Null(await app.Db.Suppliers.FindAsync(supplier.Id));
    }

    [Fact]
    public async Task DeleteDriver_and_DeleteZone_remove_unused_and_block_referenced()
    {
        await using var app = await TestApp.CreateAsync();

        var driver = DeliveryDriver.Create("طيار للحذف", "01200000001");
        var unusedZone = DeliveryZone.Create("منطقة للحذف", 15m);
        var usedZone = DeliveryZone.Create("منطقة مستخدمة", 20m);
        app.Db.DeliveryDrivers.Add(driver);
        app.Db.DeliveryZones.AddRange(unusedZone, usedZone);
        await app.Db.SaveChangesAsync();

        var customer = Customer.Create("عميل بالمنطقة", "01000000003", null, null, null, null, 0m, usedZone.Id);
        app.Db.Customers.Add(customer);
        await app.Db.SaveChangesAsync();

        var service = new ExtendedPosService(app.Db);
        Assert.True(await service.DeleteDriverAsync(driver.Id));
        Assert.True(await service.DeleteZoneAsync(unusedZone.Id));
        Assert.False(await service.DeleteZoneAsync(usedZone.Id));
    }
}
