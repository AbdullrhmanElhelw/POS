namespace POS.Domain.Inventory;

/// <summary>Culture-neutral error codes for warehouses and stock; each has a localized message in the UI.</summary>
public static class InventoryErrors
{
    public const string WarehouseNameRequired = "Warehouse.Name.Required";
    public const string WarehouseNameTooLong = "Warehouse.Name.TooLong";
    public const string WarehouseCodeRequired = "Warehouse.Code.Required";
    public const string WarehouseCodeTooLong = "Warehouse.Code.TooLong";
    public const string WarehouseCodeDuplicate = "Warehouse.Code.Duplicate";
    public const string WarehouseNotFound = "Warehouse.NotFound";
    public const string WarehouseInactive = "Warehouse.Inactive";
    public const string QuantityInvalid = "Stock.Quantity.Invalid";
    public const string InsufficientStock = "Stock.Insufficient";

    /// <summary>Error code that carries its details: product, warehouse, available, required and an optional other warehouse holding stock. The UI fills them into the translated text.</summary>
    public static string InsufficientStockDetail(string product, string warehouse, decimal available, decimal required, string? otherWarehouse = null, decimal otherQuantity = 0)
    {
        static string Clean(string value) => value.Replace('|', '/');
        static string Number(decimal value) => value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
        return otherWarehouse is null
            ? $"Stock.InsufficientDetail|{Clean(product)}|{Clean(warehouse)}|{Number(available)}|{Number(required)}"
            : $"Stock.InsufficientElsewhere|{Clean(product)}|{Clean(warehouse)}|{Number(available)}|{Number(required)}|{Clean(otherWarehouse)}|{Number(otherQuantity)}";
    }
    public const string ProductNotFound = "Stock.Product.NotFound";
    public const string MovementTypeNotAllowed = "Stock.Type.NotAllowed";
    public const string ReferenceTooLong = "Stock.Reference.TooLong";
    public const string NoteTooLong = "Stock.Note.TooLong";
    public const string TransferSameWarehouse = "Stock.Transfer.SameWarehouse";
    public const string Conflict = "Stock.Conflict";
    public const string CountNotFound = "Count.NotFound";
    public const string CountAlreadyPosted = "Count.AlreadyPosted";
    public const string CountNothingCounted = "Count.NothingCounted";
    public const string CountWarehouseEmpty = "Count.WarehouseEmpty";
}
