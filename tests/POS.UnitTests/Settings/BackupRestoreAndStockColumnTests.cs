using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Backup;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.UnitTests.Support;

namespace POS.UnitTests.Settings;

public sealed class BackupRestoreAndStockColumnTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Search_products_includes_total_stock_quantity_across_warehouses()
    {
        var productId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "عصير برتقال",
            CategoryId = 1,
            UnitId = 1,
            SellingPrice = 20m,
        })).Value;

        await _app.Sender.Send(new PostStockMovementCommand
        {
            ProductId = productId,
            WarehouseId = 1,
            Type = StockMovementType.OpeningBalance,
            Quantity = 15m,
        });

        var page = (await _app.Sender.Send(new SearchProductsQuery { Term = "عصير برتقال" })).Value!;
        var item = Assert.Single(page.Items);
        Assert.Equal(15m, item.StockQuantity);
    }

    [Fact]
    public void Restore_backup_command_validates_filename_and_requires_permission()
    {
        var validator = new RestoreBackupCommandValidator();
        Assert.False(validator.Validate(new RestoreBackupCommand("")).IsValid);
        Assert.True(validator.Validate(new RestoreBackupCommand("backup.bak")).IsValid);

        IRequirePermission req = new RestoreBackupCommand("backup.bak");
        Assert.Equal(Permissions.SystemBackup, req.Permission);
        Assert.Contains(Permissions.SettingsManage, req.AlternativePermissions!);
    }
}
