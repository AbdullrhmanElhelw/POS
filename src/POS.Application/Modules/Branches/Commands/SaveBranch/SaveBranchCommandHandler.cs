using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Branches.Commands.SaveBranch;

public sealed class SaveBranchCommandHandler(IBranchesSyncService service)
    : IRequestHandler<SaveBranchCommand, Result<int>>
{
    public Task<Result<int>> Handle(SaveBranchCommand request, CancellationToken cancellationToken) =>
        service.SaveBranchAsync(request.Id, request.Name, request.Code, request.PriceTier, request.IsActive, cancellationToken);
}
