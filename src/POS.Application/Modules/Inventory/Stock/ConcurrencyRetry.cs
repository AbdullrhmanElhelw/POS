using POS.Application.Common.Abstractions;
using POS.Application.Common.Results;
using POS.Domain.Inventory;

namespace POS.Application.Modules.Inventory.Stock;

/// <summary>
/// Runs a stock change and, if a concurrent update wins the race, reloads fresh balances and runs it again.
/// Business rules (such as insufficient stock) are re-checked against the fresh data on every attempt.
/// </summary>
public static class ConcurrencyRetry
{
    private const int MaxAttempts = 5;

    public static async Task<Result> RunAsync(IUnitOfWork unitOfWork, Func<Task> change, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await change();
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (ConcurrencyConflictException)
            {
                unitOfWork.ClearTracking();
            }
            catch
            {
                // A failed change must not leave half-added entities in the context: the next try would save them too.
                unitOfWork.ClearTracking();
                throw;
            }
        }

        return Result.Failure(InventoryErrors.Conflict);
    }
}
