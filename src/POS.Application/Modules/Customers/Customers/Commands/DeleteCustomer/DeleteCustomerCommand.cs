using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(int Id) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CustomersManage;
}
