namespace POS.Application.Modules.Customers.Customers;

public interface ICustomerFields
{
    string Name { get; }

    string? Phone { get; }

    string? Email { get; }

    string? Address { get; }

    string? Group { get; }

    string? Notes { get; }

    decimal CreditLimit { get; }
}
