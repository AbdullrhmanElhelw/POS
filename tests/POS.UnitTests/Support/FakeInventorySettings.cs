using POS.Application.Modules.Inventory;

namespace POS.UnitTests.Support;

public sealed class FakeInventorySettings : IInventorySettings
{
    public bool AllowNegativeStock { get; set; }

    public Task<bool> AllowNegativeStockAsync(CancellationToken cancellationToken) => Task.FromResult(AllowNegativeStock);
}
