using POS.Domain.Common;

namespace POS.Domain.Sales;

public sealed class SalePayment : Entity
{
    private SalePayment()
    {
    }

    public PaymentMethod Method { get; private set; }

    public decimal Amount { get; private set; }

    internal static SalePayment Create(PaymentMethod method, decimal amount) => new() { Method = method, Amount = amount };
}
