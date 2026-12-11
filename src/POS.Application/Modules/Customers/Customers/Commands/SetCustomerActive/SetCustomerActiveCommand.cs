using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Commands.SetCustomerActive;

public sealed record SetCustomerActiveCommand(int CustomerId, bool IsActive) : ICommand, IRequirePermission
{
    public string Permission => Permissions.CustomersManage;
}
