using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Registers.Commands.UpdateRegister;

public sealed class UpdateRegisterCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRegisterCommand, Result>
{
    public async Task<Result> Handle(UpdateRegisterCommand request, CancellationToken cancellationToken)
    {
        var register = await repository.GetRegisterAsync(request.Id, cancellationToken);
        if (register is null)
        {
            return Result.Failure(CashErrors.RegisterNotFound);
        }

        register.Rename(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
