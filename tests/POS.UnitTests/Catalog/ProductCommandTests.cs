using POS.Application.Common.Paging;
using POS.Application.Common.Results;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Commands.SetProductActive;
using POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;
using POS.Application.Modules.Catalog.Products.Queries.GetProduct;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Domain.Catalog;
using POS.Domain.Identity;
using POS.UnitTests.Support;

namespace POS.UnitTests.Catalog;

public class ProductCommandTests : IAsyncLifetime
{
    private TestApp _app = null!;

    private FakeCurrentUser _user => _app.User;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private Task<Result<int>> CreateAsync(CreateProductCommand command) => _app.Sender.Send(command);

    private Task<Result> UpdateAsync(int id, CreateProductCommand input) => _app.Sender.Send(new UpdateProductCommand
    {
        Id = id,
        Name = input.Name,
        Sku = input.Sku,
        Barcode = input.Barcode,
        Description = input.Description,
        CategoryId = input.CategoryId,
        BrandId = input.BrandId,
        UnitId = input.UnitId,
        PurchaseCost = input.PurchaseCost,
        SellingPrice = input.SellingPrice,
        MinimumStock = input.MinimumStock,
    });

    private Task<Result> SetActiveAsync(int id, bool isActive) => _app.Sender.Send(new SetProductActiveCommand(id, isActive));

    private async Task<ProductDto?> GetAsync(int id) => (await _app.Sender.Send(new GetProductQuery(id))).Value;

    private async Task<PagedResult<ProductDto>> SearchAsync(SearchProductsQuery query) =>
        (await _app.Sender.Send(query)).Value ?? new PagedResult<ProductDto>([], 0, 1, 20);

    private async Task<CatalogLookups> GetLookupsAsync() => (await _app.Sender.Send(new GetCatalogLookupsQuery())).Value!;

    private static CreateProductCommand Input(string sku = "SKU-1", string name = "منتج", string? barcode = null) => new()
    {
        Name = name,
        Sku = sku,
        Barcode = barcode,
        CategoryId = 1,
        UnitId = 1,
        PurchaseCost = 5,
        SellingPrice = 8,
    };

    [Fact]
    public async Task Create_persists_the_product_with_trimmed_values()
    {
        var result = await CreateAsync(Input(sku: "  SKU-1  ", name: "  شاي  "));

        Assert.True(result.IsSuccess);
        var product = await GetAsync(result.Value);
        Assert.NotNull(product);
        Assert.Equal("شاي", product.Name);
        Assert.Equal("SKU-1", product.Sku);
        Assert.True(product.IsActive);
    }

    [Fact]
    public async Task Create_with_invalid_input_returns_validation_errors_and_saves_nothing()
    {
        var result = await CreateAsync(Input(name: ""));

        Assert.False(result.IsSuccess);
        Assert.Contains(CatalogErrors.NameRequired, result.Errors);
        Assert.Equal(0, (await SearchAsync(new SearchProductsQuery { IncludeInactive = true })).TotalCount);
    }

    [Fact]
    public async Task Create_rejects_duplicate_sku()
    {
        await CreateAsync(Input(sku: "A"));

        var result = await CreateAsync(Input(sku: "A", name: "تاني"));

        Assert.Contains(CatalogErrors.SkuDuplicate, result.Errors);
    }

    [Fact]
    public async Task Create_rejects_duplicate_barcode_but_allows_many_products_without_barcode()
    {
        await CreateAsync(Input(sku: "A", barcode: "6221"));

        var duplicate = await CreateAsync(Input(sku: "B", barcode: "6221"));
        var firstWithout = await CreateAsync(Input(sku: "C"));
        var secondWithout = await CreateAsync(Input(sku: "D"));

        Assert.Contains(CatalogErrors.BarcodeDuplicate, duplicate.Errors);
        Assert.True(firstWithout.IsSuccess);
        Assert.True(secondWithout.IsSuccess);
    }

    [Fact]
    public async Task Create_rejects_unknown_category()
    {
        var result = await CreateAsync(Input() with { CategoryId = 999 });

        Assert.Contains(CatalogErrors.CategoryNotFound, result.Errors);
    }

    [Fact]
    public async Task Update_changes_the_product_and_allows_keeping_its_own_sku()
    {
        var id = (await CreateAsync(Input(sku: "A", barcode: "111"))).Value;

        var result = await UpdateAsync(id, Input(sku: "A", name: "اسم جديد", barcode: "111"));

        Assert.True(result.IsSuccess);
        Assert.Equal("اسم جديد", (await GetAsync(id))!.Name);
    }

    [Fact]
    public async Task Update_rejects_another_products_sku()
    {
        await CreateAsync(Input(sku: "A"));
        var id = (await CreateAsync(Input(sku: "B"))).Value;

        var result = await UpdateAsync(id, Input(sku: "A"));

        Assert.Contains(CatalogErrors.SkuDuplicate, result.Errors);
    }

    [Fact]
    public async Task Update_of_missing_product_fails()
    {
        var result = await UpdateAsync(12345, Input());

        Assert.Contains(CatalogErrors.ProductNotFound, result.Errors);
    }

    [Fact]
    public async Task Deactivated_products_are_hidden_unless_requested()
    {
        var id = (await CreateAsync(Input())).Value;

        await SetActiveAsync(id, false);

        Assert.Equal(0, (await SearchAsync(new SearchProductsQuery())).TotalCount);
        Assert.Equal(1, (await SearchAsync(new SearchProductsQuery { IncludeInactive = true })).TotalCount);
    }

    [Fact]
    public async Task Search_finds_products_by_barcode()
    {
        await CreateAsync(Input(sku: "A", name: "لبن", barcode: "6221234567890"));
        await CreateAsync(Input(sku: "B", name: "جبنة", barcode: "6229999999999"));

        var page = await SearchAsync(new SearchProductsQuery { Term = "6221234567890" });

        var item = Assert.Single(page.Items);
        Assert.Equal("لبن", item.Name);
    }

    [Fact]
    public async Task Search_finds_products_by_name_and_sku()
    {
        await CreateAsync(Input(sku: "MILK-1", name: "لبن"));
        await CreateAsync(Input(sku: "CHEESE-1", name: "جبنة"));

        Assert.Single((await SearchAsync(new SearchProductsQuery { Term = "جبن" })).Items);
        Assert.Single((await SearchAsync(new SearchProductsQuery { Term = "MILK" })).Items);
    }

    [Fact]
    public async Task Search_filters_by_category()
    {
        await CreateAsync(Input(sku: "A") with { CategoryId = 1 });
        await CreateAsync(Input(sku: "B") with { CategoryId = 2 });

        var page = await SearchAsync(new SearchProductsQuery { CategoryId = 2 });

        Assert.Equal("B", Assert.Single(page.Items).Sku);
    }

    [Fact]
    public async Task Search_pages_and_sorts_results()
    {
        foreach (var name in new[] { "ج", "أ", "ب", "د", "ه" })
        {
            await CreateAsync(Input(sku: $"SKU-{name}", name: name));
        }

        var secondPage = await SearchAsync(new SearchProductsQuery { Page = 2, PageSize = 2 });
        var descending = await SearchAsync(new SearchProductsQuery { SortDescending = true, PageSize = 1 });

        Assert.Equal(5, secondPage.TotalCount);
        Assert.Equal(3, secondPage.TotalPages);
        Assert.Equal(2, secondPage.Items.Count);
        Assert.Equal("ه", Assert.Single(descending.Items).Name);
    }

    [Fact]
    public async Task Lookups_are_cached_between_calls()
    {
        var first = await GetLookupsAsync();
        _app.Db.Units.Add(Unit.Create("جديدة", "ج"));
        await _app.Db.SaveChangesAsync();

        var second = await GetLookupsAsync();

        Assert.Same(first, second);
    }

    [Fact]
    public async Task Create_without_permission_is_forbidden_and_saves_nothing()
    {
        _user.Permissions = [Permissions.ProductsView];

        var result = await CreateAsync(Input());

        Assert.Contains(CommonErrors.Forbidden, result.Errors);
        Assert.Equal(0, (await SearchAsync(new SearchProductsQuery { IncludeInactive = true })).TotalCount);
    }

    [Fact]
    public async Task Update_and_deactivate_without_permission_are_forbidden()
    {
        var id = (await CreateAsync(Input())).Value;
        _user.Permissions = [Permissions.ProductsView];

        var update = await UpdateAsync(id, Input(name: "تغيير"));
        var deactivate = await SetActiveAsync(id, false);

        Assert.Contains(CommonErrors.Forbidden, update.Errors);
        Assert.Contains(CommonErrors.Forbidden, deactivate.Errors);
        Assert.Equal("منتج", (await GetAsync(id))!.Name);
    }

    [Fact]
    public async Task Reading_products_requires_the_view_permission()
    {
        var id = (await CreateAsync(Input())).Value;
        _user.Permissions = [];

        Assert.Equal(0, (await SearchAsync(new SearchProductsQuery())).TotalCount);
        Assert.Null(await GetAsync(id));
    }
}
