using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Branches.Commands.UpdateHqSyncConfig;

public sealed class UpdateHqSyncConfigCommandHandler(IBranchesSyncService service)
    : IRequestHandler<UpdateHqSyncConfigCommand, Result>
{
    public Task<Result> Handle(UpdateHqSyncConfigCommand request, CancellationToken cancellationToken) =>
        service.UpdateHqSyncConfigAsync(request.NodeRole, request.HqUrl, request.BranchCode, request.BranchSyncKey, cancellationToken);
}
