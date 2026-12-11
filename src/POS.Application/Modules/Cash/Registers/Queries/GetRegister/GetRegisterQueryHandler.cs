using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Cash;

namespace POS.Application.Modules.Cash.Registers.Queries.GetRegister;

public sealed class GetRegisterQueryHandler(ICashRepository repository) : IRequestHandler<GetRegisterQuery, Result<CashRegisterDto>>
{
    public async Task<Result<CashRegisterDto>> Handle(GetRegisterQuery request, CancellationToken cancellationToken)
    {
        var register = await repository.GetRegisterDtoAsync(request.RegisterId, cancellationToken);
        return register is null
            ? Result<CashRegisterDto>.Failure(CashErrors.RegisterNotFound)
            : Result<CashRegisterDto>.Success(register);
    }
}
