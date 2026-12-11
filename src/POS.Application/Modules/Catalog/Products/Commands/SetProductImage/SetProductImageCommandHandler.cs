using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Commands.SetProductImage;

public sealed class SetProductImageCommandHandler(ICatalogRepository repository, IProductImageStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<SetProductImageCommand, Result>
{
    public const int MaxBytes = 2 * 1024 * 1024;

    private static readonly Dictionary<string, string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp",
    };

    public async Task<Result> Handle(SetProductImageCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result.Failure(CatalogErrors.ProductNotFound);
        }

        var previous = product.ImageFileName;
        string? fileName = null;

        if (request.Content is { Length: > 0 } content)
        {
            if (content.Length > MaxBytes)
            {
                return Result.Failure(CatalogErrors.ImageTooLarge);
            }

            if (request.ContentType is null || !Extensions.TryGetValue(request.ContentType, out var extension))
            {
                return Result.Failure(CatalogErrors.ImageInvalid);
            }

            fileName = await store.SaveAsync(content, extension, cancellationToken);
        }

        product.SetImage(fileName);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (previous is not null)
        {
            store.Delete(previous);
        }

        return Result.Success();
    }
}
