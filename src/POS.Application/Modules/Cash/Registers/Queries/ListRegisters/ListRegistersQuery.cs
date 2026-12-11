using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Registers.Queries.ListRegisters;

public sealed record ListRegistersQuery(bool ActiveOnly = false) : IQuery<IReadOnlyList<CashRegisterDto>>, IRequirePermission
{
    public string Permission => Permissions.CashView;
}
