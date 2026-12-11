using POS.Domain.Common;
using POS.Domain.Customers;

namespace POS.UnitTests.Domain;

public class CustomerTests
{
    private static Customer NewCustomer(decimal creditLimit = 100) =>
        Customer.Create("أحمد", "0100", null, null, "جملة", null, creditLimit);

    [Fact]
    public void Name_is_required_and_credit_limit_cannot_be_negative()
    {
        Assert.Equal(CustomerErrors.NameRequired,
            Assert.Throws<DomainException>(() => Customer.Create(" ", null, null, null, null, null, 0)).ErrorCode);
        Assert.Equal(CustomerErrors.CreditLimitInvalid,
            Assert.Throws<DomainException>(() => Customer.Create("x", null, null, null, null, null, -1)).ErrorCode);
    }

    [Fact]
    public void Credit_is_allowed_only_up_to_the_limit()
    {
        var customer = NewCustomer(100);

        customer.EnsureCanOwe(60, 40);

        Assert.Equal(CustomerErrors.CreditLimitExceeded,
            Assert.Throws<DomainException>(() => customer.EnsureCanOwe(60, 41)).ErrorCode);
    }

    [Fact]
    public void Zero_limit_means_no_credit_and_inactive_customers_cannot_owe()
    {
        Assert.Throws<DomainException>(() => NewCustomer(0).EnsureCanOwe(0, 1));

        var customer = NewCustomer();
        customer.Deactivate();
        Assert.Equal(CustomerErrors.Inactive, Assert.Throws<DomainException>(() => customer.EnsureCanOwe(0, 1)).ErrorCode);
    }

    [Fact]
    public void Ledger_amounts_are_signed_and_must_be_positive_inputs()
    {
        Assert.Equal(50, CustomerLedgerEntry.CreditSale(1, 50, "INV-1", null).Amount);
        Assert.Equal(-20, CustomerLedgerEntry.Payment(1, 20, null, null, null).Amount);
        Assert.Throws<DomainException>(() => CustomerLedgerEntry.Payment(1, 0, null, null, null));
        Assert.Throws<DomainException>(() => CustomerLedgerEntry.CreditSale(1, -5, null, null));
    }
}
