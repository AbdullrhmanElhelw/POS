using POS.Domain.Common;

namespace POS.Domain.Customers;

public sealed class Customer : Entity
{
    public const int NameMaxLength = 150;
    public const int TextMaxLength = 200;
    public const int NotesMaxLength = 1000;

    private Customer()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string? Phone { get; private set; }

    public string? Email { get; private set; }

    public string? Address { get; private set; }

    /// <summary>Free-text customer group such as "wholesale" or "VIP", used for filtering.</summary>
    public string? Group { get; private set; }

    public string? Notes { get; private set; }

    /// <summary>The most the customer may owe. Zero means credit sales are not allowed.</summary>
    public decimal CreditLimit { get; private set; }

    public int? DeliveryZoneId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static Customer Create(
        string name, string? phone, string? email, string? address, string? group, string? notes, decimal creditLimit, int? deliveryZoneId = null)
    {
        var customer = new Customer();
        customer.UpdateDetails(name, phone, email, address, group, notes, creditLimit, deliveryZoneId);
        return customer;
    }

    public void UpdateDetails(
        string name, string? phone, string? email, string? address, string? group, string? notes, decimal creditLimit, int? deliveryZoneId = null)
    {
        if (creditLimit < 0)
        {
            throw new DomainException(CustomerErrors.CreditLimitInvalid);
        }

        Name = Text.Required(name, NameMaxLength, CustomerErrors.NameRequired, CustomerErrors.NameTooLong);
        Phone = Text.Optional(phone, TextMaxLength, CustomerErrors.TextTooLong);
        Email = Text.Optional(email, TextMaxLength, CustomerErrors.TextTooLong);
        Address = Text.Optional(address, TextMaxLength, CustomerErrors.TextTooLong);
        Group = Text.Optional(group, TextMaxLength, CustomerErrors.TextTooLong);
        Notes = Text.Optional(notes, NotesMaxLength, CustomerErrors.TextTooLong);
        CreditLimit = creditLimit;
        DeliveryZoneId = deliveryZoneId is > 0 ? deliveryZoneId : null;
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

    /// <summary>Guards a credit sale: the customer must be active and stay within the credit limit.</summary>
    public void EnsureCanOwe(decimal currentBalance, decimal additionalAmount)
    {
        if (!IsActive)
        {
            throw new DomainException(CustomerErrors.Inactive);
        }

        if (currentBalance + additionalAmount > CreditLimit)
        {
            throw new DomainException(CustomerErrors.CreditLimitExceeded);
        }
    }
}
