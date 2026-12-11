using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Backup;

public sealed class GetBackupStatusQueryHandler(IBackupService service)
    : IRequestHandler<GetBackupStatusQuery, Result<BackupStatusDto>>
{
    public async Task<Result<BackupStatusDto>> Handle(GetBackupStatusQuery request, CancellationToken cancellationToken) =>
        Result<BackupStatusDto>.Success(await service.GetStatusAsync(cancellationToken));
}
