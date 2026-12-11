using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Validation;
using POS.Domain.Catalog;

namespace POS.UnitTests.Catalog;

public class ProductFieldsValidatorTests
{
    private readonly ProductFieldsValidator<CreateProductCommand> _validator = new();

    private static CreateProductCommand ValidInput() => new()
    {
        Name = "عصير برتقال",
        Sku = "JUICE-1",
        CategoryId = 1,
        UnitId = 1,
        SellingPrice = 10,
    };

    [Fact]
    public void Valid_input_passes()
    {
        Assert.True(_validator.Validate(ValidInput()).IsValid);
    }

    [Theory]
    [InlineData("", CatalogErrors.NameRequired)]
    [InlineData("   ", CatalogErrors.NameRequired)]
    public void Name_is_required(string name, string expectedError)
    {
        var result = _validator.Validate(ValidInput() with { Name = name });

        Assert.Contains(result.Errors, e => e.ErrorMessage == expectedError);
    }

    [Fact]
    public void Name_longer_than_limit_is_rejected()
    {
        var result = _validator.Validate(ValidInput() with { Name = new string('a', Product.NameMaxLength + 1) });

        Assert.Contains(result.Errors, e => e.ErrorMessage == CatalogErrors.NameTooLong);
    }

    [Fact]
    public void Sku_is_required()
    {
        var result = _validator.Validate(ValidInput() with { Sku = "" });

        Assert.Contains(result.Errors, e => e.ErrorMessage == CatalogErrors.SkuRequired);
    }

    [Fact]
    public void Negative_amounts_are_rejected()
    {
        var result = _validator.Validate(ValidInput() with { PurchaseCost = -1, SellingPrice = -1, MinimumStock = -1 });

        var messages = result.Errors.Select(e => e.ErrorMessage).ToList();
        Assert.Contains(CatalogErrors.CostNegative, messages);
        Assert.Contains(CatalogErrors.PriceNegative, messages);
        Assert.Contains(CatalogErrors.MinimumStockNegative, messages);
    }

    [Fact]
    public void Category_and_unit_must_be_selected()
    {
        var result = _validator.Validate(ValidInput() with { CategoryId = 0, UnitId = 0 });

        var messages = result.Errors.Select(e => e.ErrorMessage).ToList();
        Assert.Contains(CatalogErrors.CategoryRequired, messages);
        Assert.Contains(CatalogErrors.UnitRequired, messages);
    }
}
