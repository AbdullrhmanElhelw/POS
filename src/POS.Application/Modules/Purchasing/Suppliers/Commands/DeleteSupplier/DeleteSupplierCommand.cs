using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.DeleteSupplier;

public sealed record DeleteSupplierCommand(int Id) : ICommand, IRequirePermission
{
    public string Permission => Permissions.SuppliersManage;
}
