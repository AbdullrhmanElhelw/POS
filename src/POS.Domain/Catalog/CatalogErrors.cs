namespace POS.Domain.Catalog;

/// <summary>Culture-neutral error codes; each one has a localized message in the UI resources.</summary>
public static class CatalogErrors
{
    public const string NameRequired = "Product.Name.Required";
    public const string NameTooLong = "Product.Name.TooLong";
    public const string SkuRequired = "Product.Sku.Required";
    public const string SkuTooLong = "Product.Sku.TooLong";
    public const string BarcodeTooLong = "Product.Barcode.TooLong";
    public const string DescriptionTooLong = "Product.Description.TooLong";
    public const string CategoryRequired = "Product.Category.Required";
    public const string UnitRequired = "Product.Unit.Required";
    public const string CostNegative = "Product.Cost.Negative";
    public const string PriceNegative = "Product.Price.Negative";
    public const string MinimumStockNegative = "Product.MinimumStock.Negative";
    public const string SkuDuplicate = "Product.Sku.Duplicate";
    public const string TaxRateInvalid = "Product.TaxRate.Invalid";
    public const string PackSizeInvalid = "Product.PackSize.Invalid";
    public const string ExtraBarcodesInvalid = "Product.ExtraBarcodes.Invalid";
    public const string ParentInvalid = "Lookup.Parent.Invalid";
    public const string BarcodeDuplicate = "Product.Barcode.Duplicate";
    public const string CategoryNotFound = "Product.Category.NotFound";
    public const string BrandNotFound = "Product.Brand.NotFound";
    public const string UnitNotFound = "Product.Unit.NotFound";
    public const string ProductNotFound = "Product.NotFound";
    public const string ProductInUse = "Product.InUse";
    public const string ImageInvalid = "Product.Image.Invalid";
    public const string ImageTooLarge = "Product.Image.TooLarge";
    public const string LookupNotFound = "Lookup.NotFound";
    public const string LookupDuplicate = "Lookup.Duplicate";
    public const string LookupInUse = "Lookup.InUse";
    public const string RecipeSelfReference = "Product.Recipe.SelfReference";
    public const string RecipeDuplicateIngredient = "Product.Recipe.DuplicateIngredient";
    public const string RecipeQuantityInvalid = "Product.Recipe.QuantityInvalid";
    public const string RecipeIngredientNotFound = "Product.Recipe.IngredientNotFound";
}
