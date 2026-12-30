using POS.Application.Modules.Cash.BusinessDay;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Queries.GetProduct;
using POS.Application.Modules.Catalog.Products.Recipes;
using POS.Application.Modules.Inventory.Stock.Commands.PostStockMovement;
using POS.Application.Modules.Inventory.Stock.Queries.GetWarehouseStock;
using POS.Application.Modules.Sales.Sales.Commands.CreateSale;
using POS.Application.Modules.Sales.Sales.Commands.VoidSale;
using POS.Domain.Catalog;
using POS.Domain.Inventory;
using POS.Domain.Sales;
using POS.UnitTests.Support;

namespace POS.UnitTests.Catalog;

public sealed class ProductRecipeTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _app.User.UserId = Guid.NewGuid();
        await _app.Sender.Send(new CreateRegisterCommand { Name = "الكاشير الرئيسي" });
        await _app.Sender.Send(new StartBusinessDayCommand(OpeningAmount: 0m));
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Saving_recipe_calculates_cost_profit_margin_and_updates_product_cost()
    {
        var rawChickenId = await CreateRawItemAsync("فرخة نية", 50m, 10m);
        var corianderId = await CreateRawItemAsync("كزبرة", 50m, 2m);
        var bagId = await CreateRawItemAsync("كيس", 1m, 20m);
        var plateId = await CreateRawItemAsync("طبق فل", 1m, 20m);

        var grilledChickenId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "فرخة مشوية",
            CategoryId = 1,
            UnitId = 1,
            Type = ProductType.Sellable,
            PurchaseCost = 0m,
            SellingPrice = 120m,
        })).Value;

        var save = await _app.Sender.Send(new SaveProductRecipeCommand(
            grilledChickenId,
            [
                new RecipeLineInput(rawChickenId, 1m),
                new RecipeLineInput(corianderId, 0.1m),
                new RecipeLineInput(bagId, 1m),
                new RecipeLineInput(plateId, 1m),
            ],
            UpdateProductCost: true));

        Assert.True(save.IsSuccess);
        var recipe = save.Value!;
        Assert.Equal(57m, recipe.CalculatedCost);
        Assert.Equal(63m, recipe.ProfitMargin);
        Assert.Equal(52.5m, recipe.ProfitMarginPercent);

        var product = (await _app.Sender.Send(new GetProductQuery(grilledChickenId))).Value!;
        Assert.Equal(57m, product.PurchaseCost);
    }

    [Fact]
    public async Task Selling_and_voiding_a_recipe_product_deducts_and_restores_raw_ingredients()
    {
        var rawChickenId = await CreateRawItemAsync("فرخة نية", 50m, 10m);
        var corianderId = await CreateRawItemAsync("كزبرة", 50m, 2m);
        var bagId = await CreateRawItemAsync("كيس", 1m, 20m);
        var plateId = await CreateRawItemAsync("طبق فل", 1m, 20m);

        var grilledChickenId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "فرخة مشوية",
            CategoryId = 1,
            UnitId = 1,
            Type = ProductType.Sellable,
            SellingPrice = 120m,
        })).Value;

        await _app.Sender.Send(new SaveProductRecipeCommand(
            grilledChickenId,
            [
                new RecipeLineInput(rawChickenId, 1m),
                new RecipeLineInput(corianderId, 0.1m),
                new RecipeLineInput(bagId, 1m),
                new RecipeLineInput(plateId, 1m),
            ],
            UpdateProductCost: true));

        var saleResult = await _app.Sender.Send(new CreateSaleCommand
        {
            WarehouseId = 1,
            Lines = [new SaleLineRequest(grilledChickenId, 2m, 0m)],
            CashTendered = 240m,
            OrderType = OrderType.Takeaway,
        });

        Assert.True(saleResult.IsSuccess);

        var stockAfterSale = (await _app.Sender.Send(new GetWarehouseStockQuery(
            1, [rawChickenId, corianderId, bagId, plateId, grilledChickenId]))).Value!;
        Assert.Equal(8m, stockAfterSale[rawChickenId]);
        Assert.Equal(1.8m, stockAfterSale[corianderId]);
        Assert.Equal(18m, stockAfterSale[bagId]);
        Assert.Equal(18m, stockAfterSale[plateId]);
        Assert.Equal(0m, stockAfterSale.GetValueOrDefault(grilledChickenId));

        var voidResult = await _app.Sender.Send(new VoidSaleCommand(saleResult.Value, "خطأ في الطلب"));
        Assert.True(voidResult.IsSuccess);

        var stockAfterVoid = (await _app.Sender.Send(new GetWarehouseStockQuery(
            1, [rawChickenId, corianderId, bagId, plateId]))).Value!;
        Assert.Equal(10m, stockAfterVoid[rawChickenId]);
        Assert.Equal(2m, stockAfterVoid[corianderId]);
        Assert.Equal(20m, stockAfterVoid[bagId]);
        Assert.Equal(20m, stockAfterVoid[plateId]);
    }

    [Fact]
    public async Task Recipe_validation_rejects_self_reference_duplicates_and_non_positive_quantities()
    {
        var rawId = await CreateRawItemAsync("خامة", 10m, 5m);
        var sellableId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "وجبة",
            CategoryId = 1,
            UnitId = 1,
            Type = ProductType.Sellable,
            SellingPrice = 50m,
        })).Value;

        var invalidQty = await _app.Sender.Send(new SaveProductRecipeCommand(
            sellableId, [new RecipeLineInput(rawId, 0m)]));
        Assert.False(invalidQty.IsSuccess);
        Assert.Contains(CatalogErrors.RecipeQuantityInvalid, invalidQty.Errors);

        var selfRef = await _app.Sender.Send(new SaveProductRecipeCommand(
            sellableId, [new RecipeLineInput(sellableId, 1m)]));
        Assert.False(selfRef.IsSuccess);
        Assert.Contains(CatalogErrors.RecipeSelfReference, selfRef.Errors);

        var duplicate = await _app.Sender.Send(new SaveProductRecipeCommand(
            sellableId, [new RecipeLineInput(rawId, 1m), new RecipeLineInput(rawId, 2m)]));
        Assert.False(duplicate.IsSuccess);
        Assert.Contains(CatalogErrors.RecipeDuplicateIngredient, duplicate.Errors);
    }

    private async Task<int> CreateRawItemAsync(string name, decimal cost, decimal initialStock)
    {
        var id = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = name,
            CategoryId = 1,
            UnitId = 1,
            Type = ProductType.StockOnly,
            PurchaseCost = cost,
            SellingPrice = 0m,
        })).Value;

        if (initialStock > 0)
        {
            await _app.Sender.Send(new PostStockMovementCommand
            {
                ProductId = id,
                WarehouseId = 1,
                Type = StockMovementType.OpeningBalance,
                Quantity = initialStock,
            });
        }

        return id;
    }
}
