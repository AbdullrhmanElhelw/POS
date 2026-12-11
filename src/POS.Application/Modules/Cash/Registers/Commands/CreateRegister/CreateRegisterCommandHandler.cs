using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Registers.Commands.CreateRegister;

public sealed class CreateRegisterCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRegisterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateRegisterCommand request, CancellationToken cancellationToken)
    {
        var register = CashRegister.Create(request.Name);
        repository.AddRegister(register);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(register.Id);
    }
}
