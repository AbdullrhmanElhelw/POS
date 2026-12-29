using POS.Domain.Catalog;
using POS.Domain.Common;

namespace POS.UnitTests.Domain;

public class ProductTests
{
    private static Product NewProduct() =>
        Product.Create("  لبن  ", " MILK ", " 6221 ", null, categoryId: 1, brandId: null, unitId: 1, purchaseCost: 5, sellingPrice: 8, minimumStock: 2);

    [Fact]
    public void Create_normalizes_text_and_starts_active()
    {
        var product = NewProduct();

        Assert.Equal("لبن", product.Name);
        Assert.Equal("MILK", product.Sku);
        Assert.Equal("6221", product.Barcode);
        Assert.Equal(8, product.SellingPrice.Amount);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Blank_barcode_is_stored_as_null()
    {
        var product = Product.Create("لبن", "MILK", "   ", null, 1, null, 1, 0, 0, 0);

        Assert.Null(product.Barcode);
    }

    [Fact]
    public void Blank_sku_is_stored_as_empty_string()
    {
        var product = Product.Create("لبن", "   ", null, null, 1, null, 1, 0, 10, 0);

        Assert.Equal(string.Empty, product.Sku);
    }

    [Theory]
    [InlineData("", "S", 1, 1, CatalogErrors.NameRequired)]
    [InlineData("N", "S", 0, 1, CatalogErrors.CategoryRequired)]
    [InlineData("N", "S", 1, 0, CatalogErrors.UnitRequired)]
    public void Invalid_details_are_rejected_by_the_entity_itself(string name, string sku, int categoryId, int unitId, string error)
    {
        var exception = Assert.Throws<DomainException>(() =>
            Product.Create(name, sku, null, null, categoryId, null, unitId, 0, 0, 0));

        Assert.Equal(error, exception.ErrorCode);
    }

    [Fact]
    public void Negative_money_and_stock_are_rejected()
    {
        var product = NewProduct();

        Assert.Equal(CatalogErrors.CostNegative, Assert.Throws<DomainException>(() => product.ChangePricing(-1, 1)).ErrorCode);
        Assert.Equal(CatalogErrors.PriceNegative, Assert.Throws<DomainException>(() => product.ChangePricing(1, -1)).ErrorCode);
        Assert.Equal(CatalogErrors.MinimumStockNegative, Assert.Throws<DomainException>(() => product.ChangeMinimumStock(-1)).ErrorCode);
    }

    [Fact]
    public void Deactivate_and_activate_toggle_the_flag_and_stamp_the_update_time()
    {
        var product = NewProduct();

        product.Deactivate();
        Assert.False(product.IsActive);
        Assert.NotNull(product.UpdatedAtUtc);

        product.Activate();
        Assert.True(product.IsActive);
    }

    [Fact]
    public void A_product_starts_without_a_pack()
    {
        var product = NewProduct();

        Assert.Equal(1, product.PackSize);
        Assert.Null(product.PackName);
    }

    [Fact]
    public void A_pack_keeps_its_name_and_size()
    {
        var product = NewProduct();
        product.SetPack(" كرتونة ", 12);

        Assert.Equal(12, product.PackSize);
        Assert.Equal("كرتونة", product.PackName);
    }

    [Fact]
    public void Pack_size_one_clears_the_pack_name()
    {
        var product = NewProduct();
        product.SetPack("كرتونة", 12);
        product.SetPack("كرتونة", 1);

        Assert.Null(product.PackName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.5)]
    [InlineData(-3)]
    public void Pack_size_below_one_is_rejected(double size)
    {
        var product = NewProduct();

        var error = Assert.Throws<DomainException>(() => product.SetPack("x", (decimal)size));
        Assert.Equal(CatalogErrors.PackSizeInvalid, error.Message);
    }
}
