using Microsoft.Extensions.Caching.Memory;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Catalog.Lookups;

/// <summary>Categories, brands and units change rarely, so they are cached for a few minutes.</summary>
public sealed class GetCatalogLookupsQueryHandler(ICatalogRepository repository, IMemoryCache cache)
    : IRequestHandler<GetCatalogLookupsQuery, Result<CatalogLookups>>
{
    public const string CacheKey = "catalog:lookups";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public async Task<Result<CatalogLookups>> Handle(GetCatalogLookupsQuery request, CancellationToken cancellationToken)
    {
        var lookups = await cache.GetOrCreateAsync(
            CacheKey,
            entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return repository.GetLookupsAsync(cancellationToken);
            });

        return Result<CatalogLookups>.Success(lookups!);
    }
}
