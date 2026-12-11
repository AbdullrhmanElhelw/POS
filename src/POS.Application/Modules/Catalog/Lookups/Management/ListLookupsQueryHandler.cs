using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Catalog.Lookups.Management;

public sealed class ListLookupsQueryHandler(ILookupRepository repository)
    : IRequestHandler<ListLookupsQuery, Result<IReadOnlyList<LookupRow>>>
{
    public async Task<Result<IReadOnlyList<LookupRow>>> Handle(ListLookupsQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyList<LookupRow>>.Success(await repository.ListAsync(request.Kind, cancellationToken));
}
