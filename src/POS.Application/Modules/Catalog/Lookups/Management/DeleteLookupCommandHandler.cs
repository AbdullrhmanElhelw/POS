using Microsoft.Extensions.Caching.Memory;
using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed class DeleteLookupCommandHandler(ILookupRepository repository, IUnitOfWork unitOfWork, IMemoryCache cache)
    : IRequestHandler<DeleteLookupCommand, Result>
{
    public async Task<Result> Handle(DeleteLookupCommand request, CancellationToken cancellationToken)
    {
        if (await repository.IsInUseAsync(request.Kind, request.Id, cancellationToken))
        {
            return Result.Failure(CatalogErrors.LookupInUse);
        }

        if (!await repository.RemoveAsync(request.Kind, request.Id, cancellationToken))
        {
            return Result.Failure(CatalogErrors.LookupNotFound);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        cache.Remove(GetCatalogLookupsQueryHandler.CacheKey);
        return Result.Success();
    }
}
