using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Settings.Queries.GetBusinessSettings;

public sealed class GetBusinessSettingsQueryHandler(BusinessSettingsProvider provider)
    : IRequestHandler<GetBusinessSettingsQuery, Result<BusinessSettingsDto>>
{
    public async Task<Result<BusinessSettingsDto>> Handle(GetBusinessSettingsQuery request, CancellationToken cancellationToken) =>
        Result<BusinessSettingsDto>.Success(await provider.GetAsync(cancellationToken));
}
