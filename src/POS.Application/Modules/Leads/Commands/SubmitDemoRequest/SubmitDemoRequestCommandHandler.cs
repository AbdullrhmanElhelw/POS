using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Leads;

namespace POS.Application.Modules.Leads.Commands.SubmitDemoRequest;

public sealed class SubmitDemoRequestCommandHandler(IDemoRequestRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitDemoRequestCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SubmitDemoRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = DemoRequest.Create(
            request.ContactName,
            request.Phone,
            request.BusinessName,
            request.BranchCount,
            request.Notes);

        repository.Add(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id);
    }
}
