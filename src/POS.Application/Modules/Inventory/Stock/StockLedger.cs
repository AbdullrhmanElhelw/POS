using POS.Application.Common.Abstractions;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock;

/// <summary>
/// The only place that changes stock: loads (or opens) the balance, applies the movement to it,
/// and queues the resulting ledger row. Saving is left to the caller so several movements can be one transaction.
/// </summary>
public sealed class StockLedger(IInventoryRepository repository, IInventorySettings settings, ICurrentUser currentUser)
{
    public async Task ApplyAsync(
        int productId,
        int warehouseId,
        StockMovementType type,
        decimal quantity,
        string? reference,
        string? note,
        CancellationToken cancellationToken)
    {
        var balance = await repository.GetBalanceAsync(productId, warehouseId, cancellationToken);
        if (balance is null)
        {
            balance = StockBalance.Open(productId, warehouseId);
            repository.AddBalance(balance);
        }

        var movement = balance.Apply(type, quantity, await settings.AllowNegativeStockAsync(cancellationToken), reference, note, currentUser.UserId);
        repository.AddMovement(movement);
    }
}
