namespace POS.Application.Modules.Catalog.Products;

/// <summary>Keeps product pictures outside the database. Implemented by Infrastructure.</summary>
public interface IProductImageStore
{
    /// <summary>Stores the picture and returns the generated file name.</summary>
    Task<string> SaveAsync(byte[] content, string extension, CancellationToken cancellationToken);

    void Delete(string fileName);
}
