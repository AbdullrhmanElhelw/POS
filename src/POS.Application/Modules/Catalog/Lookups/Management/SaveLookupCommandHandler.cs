using Microsoft.Extensions.Caching.Memory;
using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed class SaveLookupCommandHandler(ILookupRepository repository, IUnitOfWork unitOfWork, IMemoryCache cache)
    : IRequestHandler<SaveLookupCommand, Result>
{
    public async Task<Result> Handle(SaveLookupCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        if (name.Length > 0 && await repository.NameExistsAsync(request.Kind, name, request.Id, cancellationToken))
        {
            return Result.Failure(CatalogErrors.LookupDuplicate);
        }

        var parentId = request.Kind == LookupKind.Category ? request.ParentId : null;
        if (parentId is { } parent && !await repository.ParentIsValidAsync(request.Id, parent, cancellationToken))
        {
            return Result.Failure(CatalogErrors.ParentInvalid);
        }

        if (!await repository.SaveAsync(request.Kind, request.Id, name, request.Symbol, cancellationToken, parentId))
        {
            return Result.Failure(CatalogErrors.LookupNotFound);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        cache.Remove(GetCatalogLookupsQueryHandler.CacheKey);
        return Result.Success();
    }
}
