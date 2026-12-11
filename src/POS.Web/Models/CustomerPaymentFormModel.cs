using POS.Application.Modules.Customers.Customers.Commands.RecordCustomerPayment;

namespace POS.Web.Models;

public sealed class CustomerPaymentFormModel
{
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public string? Note { get; set; }

    public RecordCustomerPaymentCommand ToCommand(int customerId) => new()
    {
        CustomerId = customerId, Amount = Amount, Reference = Reference, Note = Note,
    };
}
