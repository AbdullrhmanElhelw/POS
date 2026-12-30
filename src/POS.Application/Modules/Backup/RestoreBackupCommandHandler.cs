using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Backup;

public sealed class RestoreBackupCommandHandler(IBackupService service) : IRequestHandler<RestoreBackupCommand, Result>
{
    public Task<Result> Handle(RestoreBackupCommand request, CancellationToken cancellationToken) =>
        service.RestoreBackupAsync(request.FileName, cancellationToken);
}
