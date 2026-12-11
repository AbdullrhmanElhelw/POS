using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Registers.Commands.SetRegisterActive;

/// <summary>A register with an open shift cannot be deactivated, so no shift is left running on a disabled register.</summary>
public sealed class SetRegisterActiveCommandHandler(ICashRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SetRegisterActiveCommand, Result>
{
    public async Task<Result> Handle(SetRegisterActiveCommand request, CancellationToken cancellationToken)
    {
        var register = await repository.GetRegisterAsync(request.RegisterId, cancellationToken);
        if (register is null)
        {
            return Result.Failure(CashErrors.RegisterNotFound);
        }

        if (request.IsActive)
        {
            register.Activate();
        }
        else
        {
            if (await repository.HasOpenShiftOnRegisterAsync(register.Id, cancellationToken))
            {
                return Result.Failure(CashErrors.RegisterBusy);
            }

            register.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
