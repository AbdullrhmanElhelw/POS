using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Customers.Customers.Commands.RecordCustomerPayment;

public sealed record RecordCustomerPaymentCommand : ICommand, IRequirePermission
{
    public int CustomerId { get; init; }
    public decimal Amount { get; init; }
    public string? Reference { get; init; }
    public string? Note { get; init; }

    string IRequirePermission.Permission => Permissions.CustomersCollect;
}
