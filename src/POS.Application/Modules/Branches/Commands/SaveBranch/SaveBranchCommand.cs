using POS.Application.Common.Messaging;
using POS.Domain.Catalog;
using POS.Domain.Identity;

namespace POS.Application.Modules.Branches.Commands.SaveBranch;

public sealed record SaveBranchCommand(
    int? Id,
    string Name,
    string Code,
    PriceTier PriceTier,
    bool IsActive = true) : ICommand<int>, IRequirePermission
{
    string IRequirePermission.Permission => Permissions.BranchesManage;
}
