using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Cash.Registers.Queries.GetRegister;

public sealed record GetRegisterQuery(int RegisterId) : IQuery<CashRegisterDto>, IRequirePermission
{
    public string Permission => Permissions.CashView;
}
