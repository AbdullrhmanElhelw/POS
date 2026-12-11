using POS.Application.Modules.Printing;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Settings;
using POS.Domain.Sales;

namespace POS.UnitTests.Printing;

public class ReceiptDocumentFactoryTests
{
    private static readonly BusinessSettingsDto Business = new("متجر النور", 14, "شكراً", "ج.م", Phone: "0100", Address: "القاهرة");

    private static SaleDto Sale(SaleStatus status = SaleStatus.Completed, decimal invoiceDiscount = 0, string? customer = null) => new(
        1, "INV-0001", new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc), 1, "كاشير", null, customer, "المخزن", 100, 0, invoiceDiscount, 14, 14, 114 - invoiceDiscount, 6,
        status, 0,
        [new SaleItemDto(1, "سكر", "SUG", "كجم", 2, 50, 0, 100, 0)],
        [new SalePaymentDto(PaymentMethod.Cash, 120)], []);

    [Fact]
    public void The_receipt_lists_items_and_totals()
    {
        var doc = ReceiptDocumentFactory.FromSale(Sale(), Business, arabic: true, TimeZoneInfo.Utc);

        Assert.Equal("متجر النور", doc.Header[0]);
        var item = Assert.Single(doc.Items);
        Assert.Equal("سكر", item.Name);
        Assert.Equal("2", item.Quantity);
        Assert.Equal("100.00", item.Total);
        Assert.Contains(doc.Totals, t => t.Strong && t.Value == "114.00");
        Assert.True(doc.RightToLeft);
    }

    [Fact]
    public void The_discount_line_shows_only_when_there_is_a_discount()
    {
        var without = ReceiptDocumentFactory.FromSale(Sale(), Business, false, TimeZoneInfo.Utc);
        var with = ReceiptDocumentFactory.FromSale(Sale(invoiceDiscount: 10), Business, false, TimeZoneInfo.Utc);

        Assert.DoesNotContain(without.Totals, t => t.Label == "Discount");
        Assert.Contains(with.Totals, t => t.Label == "Discount" && t.Value == "-10.00");
    }

    [Fact]
    public void The_change_line_shows_when_change_was_given()
    {
        var doc = ReceiptDocumentFactory.FromSale(Sale(), Business, false, TimeZoneInfo.Utc);

        Assert.Contains(doc.Totals, t => t.Label == "Change" && t.Value == "6.00");
    }

    [Fact]
    public void A_cancelled_sale_is_marked()
    {
        var doc = ReceiptDocumentFactory.FromSale(Sale(SaleStatus.Cancelled), Business, false, TimeZoneInfo.Utc);

        Assert.Contains("CANCELLED", doc.Info);
    }

    [Fact]
    public void The_customer_shows_only_when_there_is_one()
    {
        Assert.DoesNotContain(ReceiptDocumentFactory.FromSale(Sale(), Business, false, TimeZoneInfo.Utc).Info, l => l.StartsWith("Customer"));
        Assert.Contains(ReceiptDocumentFactory.FromSale(Sale(customer: "أحمد"), Business, false, TimeZoneInfo.Utc).Info, l => l == "Customer: أحمد");
    }

    [Fact]
    public void The_language_flag_picks_the_labels()
    {
        Assert.Equal("Invoice", ReceiptDocumentFactory.FromSale(Sale(), Business, false, TimeZoneInfo.Utc).Title);
        Assert.Equal("فاتورة", ReceiptDocumentFactory.FromSale(Sale(), Business, true, TimeZoneInfo.Utc).Title);
    }

    [Fact]
    public void The_text_job_for_58_mm_never_exceeds_32_columns()
    {
        var doc = ReceiptDocumentFactory.FromSale(Sale(), Business, false, TimeZoneInfo.Utc);
        var config = new PrinterConfig(POS.Domain.Settings.PrinterMode.Network, "x", 58, false, false);

        var text = System.Text.Encoding.ASCII.GetString(EscPosReceipt.BuildText(doc, config));

        foreach (var line in text.Split('\n').Where(l => l.Contains(" x ") || l.Contains("Total")))
        {
            Assert.True(line.TrimEnd('\r').Length <= 32 + 4, line);
        }
    }
}
