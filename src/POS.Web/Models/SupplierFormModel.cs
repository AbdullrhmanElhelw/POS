using System.ComponentModel.DataAnnotations;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Suppliers.Commands.CreateSupplier;
using POS.Application.Modules.Purchasing.Suppliers.Commands.UpdateSupplier;

namespace POS.Web.Models;

public sealed class SupplierFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    [EmailAddress(ErrorMessage = "Validation.Email")]
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? TaxNumber { get; set; }

    public static SupplierFormModel From(SupplierDto supplier) => new()
    {
        Name = supplier.Name,
        Phone = supplier.Phone,
        Email = supplier.Email,
        Address = supplier.Address,
        TaxNumber = supplier.TaxNumber,
    };

    public CreateSupplierCommand ToCreateCommand() => new()
    {
        Name = Name, Phone = Phone, Email = Email, Address = Address, TaxNumber = TaxNumber,
    };

    public UpdateSupplierCommand ToUpdateCommand(int id) => new()
    {
        Id = id, Name = Name, Phone = Phone, Email = Email, Address = Address, TaxNumber = TaxNumber,
    };
}
