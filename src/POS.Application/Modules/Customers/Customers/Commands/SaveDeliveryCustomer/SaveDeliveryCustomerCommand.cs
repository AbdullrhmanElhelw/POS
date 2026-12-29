using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Commands.SaveDeliveryCustomer;

/// <summary>Creates or updates a delivery customer's contact and zone details from the POS screen.</summary>
public sealed record SaveDeliveryCustomerCommand(
    int? CustomerId,
    string Name,
    string Phone,
    string Address,
    int? DeliveryZoneId) : ICommand<CustomerDto>, IRequirePermission
{
    public string Permission => Permissions.SalesCreate;
}
