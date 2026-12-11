using System.ComponentModel.DataAnnotations;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Commands.CreateCustomer;
using POS.Application.Modules.Customers.Customers.Commands.UpdateCustomer;

namespace POS.Web.Models;

public sealed class CustomerFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    [EmailAddress(ErrorMessage = "Validation.Email")]
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Group { get; set; }
    public string? Notes { get; set; }
    [Range(0, 1_000_000_000, ErrorMessage = "Validation.Range")]
    public decimal CreditLimit { get; set; }

    public static CustomerFormModel From(CustomerDto customer) => new()
    {
        Name = customer.Name,
        Phone = customer.Phone,
        Email = customer.Email,
        Address = customer.Address,
        Group = customer.Group,
        Notes = customer.Notes,
        CreditLimit = customer.CreditLimit,
    };

    public CreateCustomerCommand ToCreateCommand() => new()
    {
        Name = Name, Phone = Phone, Email = Email, Address = Address, Group = Group, Notes = Notes, CreditLimit = CreditLimit,
    };

    public UpdateCustomerCommand ToUpdateCommand(int id) => new()
    {
        Id = id, Name = Name, Phone = Phone, Email = Email, Address = Address, Group = Group, Notes = Notes, CreditLimit = CreditLimit,
    };
}
