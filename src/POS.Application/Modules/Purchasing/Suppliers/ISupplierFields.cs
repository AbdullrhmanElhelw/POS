namespace POS.Application.Modules.Purchasing.Suppliers;

public interface ISupplierFields
{
    string Name { get; }

    string? Phone { get; }

    string? Email { get; }

    string? Address { get; }

    string? TaxNumber { get; }
}
