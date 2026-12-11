using POS.Application.Modules.Catalog.Products;

namespace POS.UnitTests.Support;

public sealed class FakeProductImageStore : IProductImageStore
{
    public List<string> Deleted { get; } = [];

    public Task<string> SaveAsync(byte[] content, string extension, CancellationToken cancellationToken) =>
        Task.FromResult($"test{extension}");

    public void Delete(string fileName) => Deleted.Add(fileName);
}
