using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.SetSupplierActive;

public sealed record SetSupplierActiveCommand(int SupplierId, bool IsActive) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SuppliersManage;
}
