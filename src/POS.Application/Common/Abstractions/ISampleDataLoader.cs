namespace POS.Application.Common.Abstractions;

/// <summary>Loads demo data into an empty installation.</summary>
public interface ISampleDataLoader
{
    /// <summary>Returns false when the catalogue already has products and nothing was added.</summary>
    Task<bool> LoadAsync(CancellationToken cancellationToken);
}
