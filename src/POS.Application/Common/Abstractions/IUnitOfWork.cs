namespace POS.Application.Common.Abstractions;

public interface IUnitOfWork
{
    /// <exception cref="ConcurrencyConflictException">Another operation changed the same data first.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Forgets every loaded entity so the next read comes fresh from the database.</summary>
    void ClearTracking();
}
