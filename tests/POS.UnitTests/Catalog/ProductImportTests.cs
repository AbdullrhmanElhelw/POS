using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Import;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.UnitTests.Support;

namespace POS.UnitTests.Catalog;

public class ProductImportTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private static ProductImportRow Row(int n, string sku, string name = "Item", string? barcode = null, string cost = "2", string category = "New cat") =>
        new(n, name, sku, barcode, category, "Brand X", "Box", cost, "3,5", "1", null);

    private async Task<int> CountProductsAsync() =>
        (await _app.Sender.Send(new SearchProductsQuery())).Value!.TotalCount;

    [Fact]
    public async Task Preview_checks_rows_but_saves_nothing()
    {
        var result = (await _app.Sender.Send(new ImportProductsCommand([Row(2, "A1")], false))).Value!;

        Assert.Equal(1, result.ReadyCount);
        Assert.Equal(0, await CountProductsAsync());
    }

    [Fact]
    public async Task Commit_creates_products_and_missing_lookups()
    {
        var result = (await _app.Sender.Send(new ImportProductsCommand([Row(2, "A1"), Row(3, "A2")], true))).Value!;

        Assert.Equal(2, result.ReadyCount);
        Assert.Equal(2, await CountProductsAsync());
    }

    [Fact]
    public async Task Existing_sku_is_skipped_and_bad_rows_are_reported()
    {
        await _app.Sender.Send(new CreateProductCommand { Name = "Old", Sku = "OLD", CategoryId = 1, UnitId = 1 });
        var rows = new[] { Row(2, "OLD"), Row(3, "X1", cost: "abc"), Row(4, "X2"), Row(5, "X2") };

        var result = (await _app.Sender.Send(new ImportProductsCommand(rows, true))).Value!;

        Assert.Equal(1, result.SkippedCount);
        Assert.Equal(2, result.InvalidCount);
        Assert.Equal(1, result.ReadyCount);
        Assert.Equal(2, await CountProductsAsync());
    }
}
