namespace POS.Application.Modules.Inventory;

/// <summary>Inventory behavior chosen by the business owner. Read from the business settings.</summary>
public interface IInventorySettings
{
    /// <summary>When false (the default), no movement may take a balance below zero.</summary>
    Task<bool> AllowNegativeStockAsync(CancellationToken cancellationToken);
}
