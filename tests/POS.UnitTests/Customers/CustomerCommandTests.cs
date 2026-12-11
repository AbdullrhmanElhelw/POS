using POS.Application.Modules.Customers.Customers.Commands.CreateCustomer;
using POS.Application.Modules.Customers.Customers.Commands.RecordCustomerPayment;
using POS.Application.Modules.Customers.Customers.Commands.SetCustomerActive;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomer;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomerLedger;
using POS.Application.Modules.Customers.Customers.Queries.SearchCustomers;
using POS.Domain.Customers;
using POS.Domain.Identity;
using POS.UnitTests.Support;

namespace POS.UnitTests.Customers;

public class CustomerCommandTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _customerId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _customerId = (await _app.Sender.Send(new CreateCustomerCommand { Name = "أحمد", Phone = "0100", CreditLimit = 500 })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task AddCreditSale(decimal amount)
    {
        _app.Db.CustomerLedgerEntries.Add(CustomerLedgerEntry.CreditSale(_customerId, amount, "INV", null));
        await _app.Db.SaveChangesAsync();
    }

    [Fact]
    public async Task Creating_a_customer_validates_the_fields()
    {
        var result = await _app.Sender.Send(new CreateCustomerCommand { Name = "", CreditLimit = -1 });

        Assert.False(result.IsSuccess);
        Assert.Contains(CustomerErrors.NameRequired, result.Errors);
        Assert.Contains(CustomerErrors.CreditLimitInvalid, result.Errors);
    }

    [Fact]
    public async Task Balance_is_credit_sales_minus_payments()
    {
        await AddCreditSale(300);

        var pay = await _app.Sender.Send(new RecordCustomerPaymentCommand { CustomerId = _customerId, Amount = 120 });
        var customer = (await _app.Sender.Send(new GetCustomerQuery(_customerId))).Value!;
        var ledger = (await _app.Sender.Send(new GetCustomerLedgerQuery(_customerId))).Value!;

        Assert.True(pay.IsSuccess);
        Assert.Equal(180, customer.Balance);
        Assert.Equal(2, ledger.TotalCount);
        Assert.Equal(LedgerEntryType.Payment, ledger.Items[0].Type);
    }

    [Fact]
    public async Task A_payment_cannot_exceed_the_balance()
    {
        await AddCreditSale(50);

        var result = await _app.Sender.Send(new RecordCustomerPaymentCommand { CustomerId = _customerId, Amount = 51 });

        Assert.Contains(CustomerErrors.PaymentExceedsBalance, result.Errors);
    }

    [Fact]
    public async Task Search_can_show_only_customers_who_owe_and_hides_inactive_ones()
    {
        var other = (await _app.Sender.Send(new CreateCustomerCommand { Name = "سعيد" })).Value;
        await AddCreditSale(10);
        await _app.Sender.Send(new SetCustomerActiveCommand(other, false));

        var owing = (await _app.Sender.Send(new SearchCustomersQuery { OwingOnly = true })).Value!;
        var active = (await _app.Sender.Send(new SearchCustomersQuery())).Value!;
        var all = (await _app.Sender.Send(new SearchCustomersQuery { IncludeInactive = true })).Value!;

        Assert.Single(owing.Items);
        Assert.Single(active.Items);
        Assert.Equal(2, all.TotalCount);
    }

    [Fact]
    public async Task Users_without_the_permission_are_refused()
    {
        _app.User.Permissions = [Permissions.CustomersView];

        var create = await _app.Sender.Send(new CreateCustomerCommand { Name = "x" });
        var pay = await _app.Sender.Send(new RecordCustomerPaymentCommand { CustomerId = _customerId, Amount = 1 });

        Assert.False(create.IsSuccess);
        Assert.False(pay.IsSuccess);
    }
}
