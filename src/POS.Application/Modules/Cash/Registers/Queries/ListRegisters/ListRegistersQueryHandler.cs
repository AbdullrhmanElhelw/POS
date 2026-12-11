using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Cash.Registers.Queries.ListRegisters;

public sealed class ListRegistersQueryHandler(ICashRepository repository)
    : IRequestHandler<ListRegistersQuery, Result<IReadOnlyList<CashRegisterDto>>>
{
    public async Task<Result<IReadOnlyList<CashRegisterDto>>> Handle(ListRegistersQuery request, CancellationToken cancellationToken) =>
        Result<IReadOnlyList<CashRegisterDto>>.Success(await repository.ListRegistersAsync(request.ActiveOnly, cancellationToken));
}
