namespace POS.Application.Modules.Catalog.Products.Import;

public enum ProductImportStatus
{
    /// <summary>The row is valid and will be (or was) created.</summary>
    Ready,

    /// <summary>The SKU already exists, so the row is left alone.</summary>
    Skipped,

    /// <summary>The row has a problem; see the error code.</summary>
    Invalid,
}
