using POS.Domain.Common;

namespace POS.Domain.Catalog;

/// <summary>
/// A sellable item. Every change goes through a method that enforces the product rules,
/// so an invalid product can never exist.
/// </summary>
public sealed class Product : Entity
{
    public const int NameMaxLength = 200;
    public const int SkuMaxLength = 50;
    public const int BarcodeMaxLength = 50;
    public const int DescriptionMaxLength = 1000;

    private readonly List<ProductRecipeItem> _recipeItems = [];

    private Product()
    {
    }

    public IReadOnlyList<ProductRecipeItem> RecipeItems => _recipeItems;

    public bool HasRecipe => _recipeItems.Count > 0;

    public void SetRecipe(IEnumerable<(int IngredientProductId, decimal Quantity)> items)
    {
        var list = items.ToList();
        if (list.Select(i => i.IngredientProductId).Distinct().Count() != list.Count)
        {
            throw new DomainException(CatalogErrors.RecipeDuplicateIngredient);
        }

        _recipeItems.Clear();
        foreach (var item in list)
        {
            _recipeItems.Add(ProductRecipeItem.Create(Id, item.IngredientProductId, item.Quantity));
        }

        MarkUpdated();
    }

    public string Name { get; private set; } = string.Empty;

    public string Sku { get; private set; } = string.Empty;

    public string? Barcode { get; private set; }

    public const int MaxExtraBarcodes = 5;

    /// <summary>Other codes that also find this product (a second supplier code, a case barcode), stored as ";a;b;" so a code matches exactly.</summary>
    public string? ExtraBarcodes { get; private set; }

    public static IReadOnlyList<string> ParseBarcodes(string? raw) =>
        (raw ?? string.Empty).Split(['\n', '\r', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>Tax rate that replaces the invoice default for this product, or null to use the default.</summary>
    public decimal? TaxRatePercent { get; private set; }

    /// <summary>False means the cashier cannot give a line discount on this product.</summary>
    public bool DiscountAllowed { get; private set; } = true;

    /// <summary>False means the product is stock-only (raw material) and hidden from POS checkout.</summary>
    public ProductType Type { get; private set; } = ProductType.Sellable;

    /// <summary>Optional per-product kitchen printer override. When null, the category's printer route is used.</summary>
    public int? KitchenPrinterId { get; private set; }

    public void SetKitchenPrinter(int? kitchenPrinterId)
    {
        KitchenPrinterId = kitchenPrinterId is > 0 ? kitchenPrinterId : null;
        MarkUpdated();
    }

    public void SetType(ProductType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException(CatalogErrors.NameRequired);
        }

        Type = type;
        MarkUpdated();
    }

    /// <summary>Name of the bigger selling or buying pack (carton, box). Empty when the product has no pack.</summary>
    public string? PackName { get; private set; }

    /// <summary>How many base units one pack holds. 1 means no pack.</summary>
    public decimal PackSize { get; private set; } = 1;

    public void SetPack(string? packName, decimal packSize)
    {
        if (packSize is < 1 or > 100000)
        {
            throw new DomainException(CatalogErrors.PackSizeInvalid);
        }

        PackSize = packSize;
        PackName = packSize == 1 ? null : Text.Optional(packName, 30, CatalogErrors.NameTooLong);
        MarkUpdated();
    }

    public void SetTaxAndDiscount(decimal? taxRatePercent, bool discountAllowed)
    {
        if (taxRatePercent is < 0 or > 100)
        {
            throw new DomainException(CatalogErrors.TaxRateInvalid);
        }

        TaxRatePercent = taxRatePercent;
        DiscountAllowed = discountAllowed;
        MarkUpdated();
    }

    public void SetExtraBarcodes(string? raw)
    {
        var codes = ParseBarcodes(raw).Where(c => !string.Equals(c, Barcode, StringComparison.OrdinalIgnoreCase)).ToList();
        if (codes.Count > MaxExtraBarcodes || codes.Any(c => c.Length > BarcodeMaxLength))
        {
            throw new DomainException(CatalogErrors.ExtraBarcodesInvalid);
        }

        ExtraBarcodes = codes.Count == 0 ? null : ";" + string.Join(";", codes) + ";";
        MarkUpdated();
    }

    public string? Description { get; private set; }

    public int CategoryId { get; private set; }

    public Category? Category { get; private set; }

    public int? BrandId { get; private set; }

    public Brand? Brand { get; private set; }

    public int UnitId { get; private set; }

    public Unit? Unit { get; private set; }

    public Money PurchaseCost { get; private set; }

    public Money SellingPrice { get; private set; }

    public decimal? SellingPrice2 { get; private set; }

    public decimal? SellingPrice3 { get; private set; }

    public decimal? SellingPrice4 { get; private set; }

    public decimal GetSellingPrice(PriceTier tier) => tier switch
    {
        PriceTier.Tier2 when SellingPrice2 is { } p2 => p2,
        PriceTier.Tier3 when SellingPrice3 is { } p3 => p3,
        PriceTier.Tier4 when SellingPrice4 is { } p4 => p4,
        _ => SellingPrice.Amount,
    };

    public void SetTierPrices(decimal? sellingPrice2, decimal? sellingPrice3, decimal? sellingPrice4)
    {
        if (sellingPrice2 < 0 || sellingPrice3 < 0 || sellingPrice4 < 0)
        {
            throw new DomainException(CatalogErrors.PriceNegative);
        }

        SellingPrice2 = sellingPrice2;
        SellingPrice3 = sellingPrice3;
        SellingPrice4 = sellingPrice4;
        MarkUpdated();
    }

    public Quantity MinimumStock { get; private set; }

    public bool IsActive { get; private set; } = true;

    /// <summary>Name of the stored picture file, or null when the product has no picture.</summary>
    public string? ImageFileName { get; private set; }

    public static Product Create(
        string name,
        string sku,
        string? barcode,
        string? description,
        int categoryId,
        int? brandId,
        int unitId,
        decimal purchaseCost,
        decimal sellingPrice,
        decimal minimumStock)
    {
        var product = new Product();
        product.UpdateDetails(name, sku, barcode, description, categoryId, brandId, unitId);
        product.ChangePricing(purchaseCost, sellingPrice);
        product.ChangeMinimumStock(minimumStock);
        return product;
    }

    public void UpdateDetails(
        string name, string sku, string? barcode, string? description, int categoryId, int? brandId, int unitId)
    {
        if (categoryId <= 0)
        {
            throw new DomainException(CatalogErrors.CategoryRequired);
        }

        if (unitId <= 0)
        {
            throw new DomainException(CatalogErrors.UnitRequired);
        }

        Name = Text.Required(name, NameMaxLength, CatalogErrors.NameRequired, CatalogErrors.NameTooLong);
        Sku = Text.Optional(sku, SkuMaxLength, CatalogErrors.SkuTooLong) ?? string.Empty;
        Barcode = Text.Optional(barcode, BarcodeMaxLength, CatalogErrors.BarcodeTooLong);
        Description = Text.Optional(description, DescriptionMaxLength, CatalogErrors.DescriptionTooLong);
        CategoryId = categoryId;
        BrandId = brandId;
        UnitId = unitId;
        MarkUpdated();
    }

    public void ChangePricing(decimal purchaseCost, decimal sellingPrice)
    {
        PurchaseCost = Money.From(purchaseCost, CatalogErrors.CostNegative);
        SellingPrice = Money.From(sellingPrice, CatalogErrors.PriceNegative);
        MarkUpdated();
    }

    public void ChangeMinimumStock(decimal minimumStock)
    {
        MinimumStock = Quantity.From(minimumStock, CatalogErrors.MinimumStockNegative);
        MarkUpdated();
    }

    public void SetImage(string? fileName)
    {
        ImageFileName = fileName;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
