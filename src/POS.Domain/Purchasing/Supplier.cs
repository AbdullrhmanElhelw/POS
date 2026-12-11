using POS.Domain.Common;

namespace POS.Domain.Purchasing;

public sealed class Supplier : Entity
{
    public const int NameMaxLength = 150;
    public const int ContactMaxLength = 200;

    private Supplier()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string? Phone { get; private set; }

    public string? Email { get; private set; }

    public string? Address { get; private set; }

    public string? TaxNumber { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static Supplier Create(string name, string? phone, string? email, string? address, string? taxNumber)
    {
        var supplier = new Supplier();
        supplier.UpdateDetails(name, phone, email, address, taxNumber);
        return supplier;
    }

    public void UpdateDetails(string name, string? phone, string? email, string? address, string? taxNumber)
    {
        Name = Text.Required(name, NameMaxLength, PurchasingErrors.SupplierNameRequired, PurchasingErrors.SupplierNameTooLong);
        Phone = Text.Optional(phone, ContactMaxLength, PurchasingErrors.SupplierContactTooLong);
        Email = Text.Optional(email, ContactMaxLength, PurchasingErrors.SupplierContactTooLong);
        Address = Text.Optional(address, ContactMaxLength, PurchasingErrors.SupplierContactTooLong);
        TaxNumber = Text.Optional(taxNumber, ContactMaxLength, PurchasingErrors.SupplierContactTooLong);
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
