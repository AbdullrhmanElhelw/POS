using POS.Domain.Common;
using POS.Domain.Sales;

namespace POS.UnitTests.Domain;

public class SaleTests
{
    private static SaleLineInput Line(int productId = 1, decimal qty = 2, decimal price = 10, decimal discount = 0) =>
        new(productId, "سكر", "SUG", "kg", qty, price, 6, discount);

    private static Sale Create(IReadOnlyList<SaleLineInput> lines, SaleTender tender, decimal invoiceDiscount = 0, decimal tax = 0, int? customerId = null) =>
        Sale.Create(1, Guid.NewGuid(), "كاشير", customerId, 1, lines, invoiceDiscount, tax, tender);

    [Fact]
    public void A_product_can_carry_its_own_tax_rate()
    {
        var totals = SaleTotals.Calculate([new PricedLine(1, 100, 0, 0), new PricedLine(1, 100, 0)], 0, 14);

        Assert.Equal(14, totals.Tax);
        Assert.Equal(214, totals.Total);
    }

    [Fact]
    public void Invoice_discount_is_shared_across_lines_before_tax()
    {
        var totals = SaleTotals.Calculate([new PricedLine(1, 100, 0, 0), new PricedLine(1, 100, 0, 10)], 20, 14);

        Assert.Equal(9, totals.Tax);
        Assert.Equal(189, totals.Total);
    }

    [Fact]
    public void Sale_keeps_the_line_tax_rate_in_its_total()
    {
        var line = new SaleLineInput(1, "x", "X", "u", 1, 100, 60, 0, 0);
        var sale = Sale.Create(1, Guid.NewGuid(), "c", null, 1, [line, line with { ProductId = 2, TaxRatePercent = null }], 0, 14, new SaleTender(300, 0, 0));

        Assert.Equal(14, sale.TaxAmount);
        Assert.Equal(214, sale.Total);
    }

    [Fact]
    public void Voiding_marks_the_sale_cancelled_with_who_and_why()
    {
        var sale = Create([Line()], new SaleTender(50, 0, 0));

        sale.Void("خطأ", "أحمد");

        Assert.True(sale.IsVoided);
        Assert.Equal(SaleStatus.Cancelled, sale.Status);
        Assert.Equal("خطأ", sale.VoidReason);
        Assert.Equal("أحمد", sale.VoidedBy);
    }

    [Fact]
    public void Voiding_twice_or_without_a_reason_is_rejected()
    {
        var sale = Create([Line()], new SaleTender(50, 0, 0));

        Assert.Throws<DomainException>(() => sale.Void(null, "x"));
        sale.Void("x", "x");
        Assert.Throws<DomainException>(() => sale.Void("x", "x"));
    }

    [Fact]
    public void A_sale_with_returns_cannot_be_voided()
    {
        var sale = Create([Line(qty: 2)], new SaleTender(50, 0, 0));
        sale.Return([new ReturnLineInput(1, 1, true)], RefundMethod.Cash, null, 1, Guid.NewGuid(), "u");

        Assert.Throws<DomainException>(() => sale.Void("x", "x"));
    }

    [Fact]
    public void A_voided_sale_cannot_take_returns()
    {
        var sale = Create([Line(qty: 2)], new SaleTender(50, 0, 0));
        sale.Void("x", "x");

        Assert.Throws<DomainException>(() => sale.Return([new ReturnLineInput(1, 1, true)], RefundMethod.Cash, null, 1, Guid.NewGuid(), "u"));
    }

    [Fact]
    public void Discount_above_the_configured_limit_is_rejected()
    {
        Assert.Throws<DomainException>(() =>
            Sale.Create(1, Guid.NewGuid(), "كاشير", null, 1, [Line(qty: 10)], 30, 0, new SaleTender(100, 0, 0), "INV", 20m));
    }

    [Fact]
    public void Invoice_number_uses_the_configured_prefix()
    {
        var sale = Sale.Create(1, Guid.NewGuid(), "كاشير", null, 1, [Line()], 0, 0, new SaleTender(50, 0, 0), "SHOP");

        Assert.StartsWith("SHOP-", sale.Number);
    }

    [Fact]
    public void Totals_apply_line_discount_invoice_discount_then_tax()
    {
        var totals = SaleTotals.Calculate([new PricedLine(2, 50, 10), new PricedLine(1, 20, 0)], 10, 14);

        Assert.Equal(120, totals.Subtotal);
        Assert.Equal(10, totals.LineDiscounts);
        Assert.Equal(14, totals.Tax);
        Assert.Equal(114, totals.Total);
    }

    [Fact]
    public void Cash_sale_gives_change_and_records_only_the_amount_due()
    {
        var sale = Create([Line()], new SaleTender(50, 0, 0));

        Assert.Equal(20, sale.Total);
        Assert.Equal(30, sale.ChangeGiven);
        Assert.Equal(20, sale.CashAmount);
        Assert.Single(sale.Payments);
    }

    [Fact]
    public void Split_payment_between_card_cash_and_credit_must_add_up()
    {
        var sale = Create([Line(qty: 10)], new SaleTender(40, 30, 30), customerId: 5);

        Assert.Equal(100, sale.Total);
        Assert.Equal(40, sale.CashAmount);
        Assert.Equal(30, sale.CreditAmount);
        Assert.Equal(70, sale.PaidAmount);
        Assert.Equal(3, sale.Payments.Count);
    }

    [Fact]
    public void Payment_rules_are_enforced()
    {
        Assert.Equal(SalesErrors.PaymentShort, Assert.Throws<DomainException>(() => Create([Line()], new SaleTender(10, 0, 0))).ErrorCode);
        Assert.Equal(SalesErrors.PaymentExceedsTotal, Assert.Throws<DomainException>(() => Create([Line()], new SaleTender(0, 25, 0))).ErrorCode);
        Assert.Equal(SalesErrors.CreditNeedsCustomer, Assert.Throws<DomainException>(() => Create([Line()], new SaleTender(0, 0, 20))).ErrorCode);
        Assert.Equal(SalesErrors.PaymentInvalid, Assert.Throws<DomainException>(() => Create([Line()], new SaleTender(-1, 0, 0))).ErrorCode);
    }

    [Fact]
    public void Lines_and_discounts_are_validated()
    {
        var pay = new SaleTender(1000, 0, 0);
        Assert.Equal(SalesErrors.LinesRequired, Assert.Throws<DomainException>(() => Create([], pay)).ErrorCode);
        Assert.Equal(SalesErrors.DuplicateProduct, Assert.Throws<DomainException>(() => Create([Line(), Line()], pay)).ErrorCode);
        Assert.Equal(SalesErrors.QuantityInvalid, Assert.Throws<DomainException>(() => Create([Line(qty: 0)], pay)).ErrorCode);
        Assert.Equal(SalesErrors.LineDiscountInvalid, Assert.Throws<DomainException>(() => Create([Line(discount: 21)], pay)).ErrorCode);
        Assert.Equal(SalesErrors.InvoiceDiscountInvalid, Assert.Throws<DomainException>(() => Create([Line()], pay, invoiceDiscount: 21)).ErrorCode);
        Assert.Equal(SalesErrors.TotalInvalid, Assert.Throws<DomainException>(() => Create([Line()], pay, invoiceDiscount: 20)).ErrorCode);
    }
}
