using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Commands.SetProductImage;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Settings.Commands.SetBusinessLogo;

public sealed class SetBusinessLogoCommandHandler(
    IBusinessSettingsRepository repository, IProductImageStore store, BusinessSettingsProvider provider, IUnitOfWork unitOfWork)
    : IRequestHandler<SetBusinessLogoCommand, Result>
{
    private static readonly Dictionary<string, string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp",
    };

    public async Task<Result> Handle(SetBusinessLogoCommand request, CancellationToken cancellationToken)
    {
        var settings = await repository.GetForUpdateAsync(cancellationToken);
        var previous = settings.LogoFileName;
        string? fileName = null;

        if (request.Content is { Length: > 0 } content)
        {
            if (content.Length > SetProductImageCommandHandler.MaxBytes)
            {
                return Result.Failure(CatalogErrors.ImageTooLarge);
            }

            if (request.ContentType is null || !Extensions.TryGetValue(request.ContentType, out var extension))
            {
                return Result.Failure(CatalogErrors.ImageInvalid);
            }

            fileName = await store.SaveAsync(content, extension, cancellationToken);
        }

        settings.SetLogo(fileName);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        provider.Invalidate();
        if (previous is not null)
        {
            store.Delete(previous);
        }

        return Result.Success();
    }
}
