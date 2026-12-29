using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand : ICommand, ICustomerFields, IRequirePermission
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? Group { get; init; }
    public string? Notes { get; init; }
    public decimal CreditLimit { get; init; }
    public int? DeliveryZoneId { get; init; }

    string IRequirePermission.Permission => Permissions.CustomersManage;
}
