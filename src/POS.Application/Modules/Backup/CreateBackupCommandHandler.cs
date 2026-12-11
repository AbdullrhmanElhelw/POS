using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Backup;

public sealed class CreateBackupCommandHandler(IBackupService service) : IRequestHandler<CreateBackupCommand, Result>
{
    public Task<Result> Handle(CreateBackupCommand request, CancellationToken cancellationToken) =>
        service.CreateBackupAsync(cancellationToken);
}
