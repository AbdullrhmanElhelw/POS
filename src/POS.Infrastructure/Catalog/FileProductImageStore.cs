using Microsoft.Extensions.Options;
using POS.Application.Modules.Catalog.Products;

namespace POS.Infrastructure.Catalog;

public sealed class ProductImageOptions
{
    public const string SectionName = "ProductImages";

    /// <summary>Folder for the picture files. Empty means App_Data/product-images next to the application.</summary>
    public string Directory { get; set; } = string.Empty;
}

/// <summary>Stores pictures as files named with a random id, so file names never come from user input.</summary>
public sealed class FileProductImageStore(IOptions<ProductImageOptions> options) : IProductImageStore
{
    public string Directory => string.IsNullOrWhiteSpace(options.Value.Directory)
        ? Path.Combine(AppContext.BaseDirectory, "App_Data", "product-images")
        : options.Value.Directory;

    public async Task<string> SaveAsync(byte[] content, string extension, CancellationToken cancellationToken)
    {
        System.IO.Directory.CreateDirectory(Directory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await File.WriteAllBytesAsync(Path.Combine(Directory, fileName), content, cancellationToken);
        return fileName;
    }

    public void Delete(string fileName)
    {
        var path = Path.Combine(Directory, Path.GetFileName(fileName));
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
