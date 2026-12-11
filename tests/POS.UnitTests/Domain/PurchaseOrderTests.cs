using POS.Domain.Common;
using POS.Domain.Purchasing;

namespace POS.UnitTests.Domain;

public class PurchaseOrderTests
{
    private static PurchaseOrder NewOrder() => PurchaseOrder.Create(
        1, 1, [new PurchaseLine(10, 10, 2.5m), new PurchaseLine(11, 4, 5m)], null, null);

    [Fact]
    public void A_new_order_is_a_draft_with_a_total()
    {
        var order = NewOrder();

        Assert.Equal(PurchaseOrderStatus.Draft, order.Status);
        Assert.Equal(45m, order.Total);
        Assert.StartsWith("PO-", order.Number);
    }

    [Fact]
    public void An_order_needs_lines_and_rejects_duplicates_and_bad_numbers()
    {
        Assert.Equal(PurchasingErrors.OrderNeedsLines, Assert.Throws<DomainException>(() => PurchaseOrder.Create(1, 1, [], null, null)).ErrorCode);
        Assert.Equal(PurchasingErrors.OrderDuplicateProduct, Assert.Throws<DomainException>(() =>
            PurchaseOrder.Create(1, 1, [new PurchaseLine(1, 1, 1), new PurchaseLine(1, 2, 1)], null, null)).ErrorCode);
        Assert.Equal(PurchasingErrors.OrderQuantityInvalid, Assert.Throws<DomainException>(() =>
            PurchaseOrder.Create(1, 1, [new PurchaseLine(1, 0, 1)], null, null)).ErrorCode);
        Assert.Equal(PurchasingErrors.OrderCostInvalid, Assert.Throws<DomainException>(() =>
            PurchaseOrder.Create(1, 1, [new PurchaseLine(1, 1, -1)], null, null)).ErrorCode);
    }

    [Fact]
    public void A_draft_cannot_be_received()
    {
        var order = NewOrder();

        var error = Assert.Throws<DomainException>(() => order.Receive([new ReceivedLine(10, 1)], null, null));

        Assert.Equal(PurchasingErrors.OrderWrongStatus, error.ErrorCode);
    }

    [Fact]
    public void Partial_then_full_receiving_moves_the_status_and_prices_each_receipt_at_the_order_cost()
    {
        var order = NewOrder();
        order.Approve();

        var first = order.Receive([new ReceivedLine(10, 4)], "INV-1", null);
        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.Equal(10m, first.Total);

        var second = order.Receive([new ReceivedLine(10, 6), new ReceivedLine(11, 4)], null, null);
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        Assert.Equal(35m, second.Total);
    }

    [Fact]
    public void Receiving_more_than_ordered_or_an_unknown_product_is_rejected()
    {
        var order = NewOrder();
        order.Approve();

        Assert.Equal(PurchasingErrors.ReceiveTooMuch, Assert.Throws<DomainException>(() => order.Receive([new ReceivedLine(10, 11)], null, null)).ErrorCode);
        Assert.Equal(PurchasingErrors.ReceiveUnknownProduct, Assert.Throws<DomainException>(() => order.Receive([new ReceivedLine(99, 1)], null, null)).ErrorCode);
        Assert.Equal(PurchasingErrors.ReceiveNothing, Assert.Throws<DomainException>(() => order.Receive([new ReceivedLine(10, 0)], null, null)).ErrorCode);
    }

    [Fact]
    public void Only_an_order_with_nothing_received_can_be_cancelled()
    {
        var order = NewOrder();
        order.Approve();
        order.Receive([new ReceivedLine(10, 1)], null, null);

        Assert.Equal(PurchasingErrors.OrderWrongStatus, Assert.Throws<DomainException>(order.Cancel).ErrorCode);

        var draft = NewOrder();
        draft.Cancel();
        Assert.Equal(PurchaseOrderStatus.Cancelled, draft.Status);
    }

    [Fact]
    public void A_payment_must_be_positive()
    {
        Assert.Equal(PurchasingErrors.PaymentAmountInvalid,
            Assert.Throws<DomainException>(() => SupplierPayment.Record(1, 0, null, null, null, null)).ErrorCode);
    }
}
