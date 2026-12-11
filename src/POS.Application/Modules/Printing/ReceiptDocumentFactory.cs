using System.Globalization;
using POS.Application.Modules.Sales;
using POS.Application.Modules.Settings;
using POS.Domain.Sales;

namespace POS.Application.Modules.Printing;

public static class ReceiptDocumentFactory
{
    private sealed record Labels(string Invoice, string Date, string Cashier, string Customer, string Item, string Qty, string Price, string Total,
        string Subtotal, string Discount, string Tax, string Paid, string Change, string Phone, string TaxNumber, string Cancelled, string TestTitle, string TestBody);

    private static readonly Labels Arabic = new("فاتورة", "التاريخ", "الكاشير", "العميل", "الصنف", "الكمية", "السعر", "الإجمالي",
        "المجموع", "الخصم", "الضريبة", "المدفوع", "الباقي", "هاتف", "الرقم الضريبي", "ملغاة", "اختبار الطابعة", "الطباعة تعمل بشكل سليم");

    private static readonly Labels English = new("Invoice", "Date", "Cashier", "Customer", "Item", "Qty", "Price", "Total",
        "Subtotal", "Discount", "Tax", "Paid", "Change", "Phone", "Tax no.", "CANCELLED", "Printer test", "Printing works");

    public static ReceiptDocument FromSale(SaleDto sale, BusinessSettingsDto settings, bool arabic, TimeZoneInfo? zone = null)
    {
        var l = arabic ? Arabic : English;
        var culture = CultureInfo.InvariantCulture;
        var currency = CurrencyFormat.From(settings);
        string Money(decimal value) => currency.Number(value, culture);
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(sale.CreatedAtUtc, DateTimeKind.Utc), zone ?? TimeZoneInfo.Local);

        var header = new List<string> { settings.BusinessName };
        AddIfAny(header, settings.Address);
        AddIfAny(header, string.IsNullOrWhiteSpace(settings.Phone) ? null : $"{l.Phone}: {settings.Phone}");
        AddIfAny(header, string.IsNullOrWhiteSpace(settings.TaxNumber) ? null : $"{l.TaxNumber}: {settings.TaxNumber}");

        var info = new List<string>
        {
            $"{l.Invoice}: {sale.Number}",
            $"{l.Date}: {local:yyyy-MM-dd HH:mm}",
            $"{l.Cashier}: {sale.CashierName}",
        };
        AddIfAny(info, string.IsNullOrWhiteSpace(sale.CustomerName) ? null : $"{l.Customer}: {sale.CustomerName}");
        if (sale.Status == SaleStatus.Cancelled)
        {
            info.Add(l.Cancelled);
        }

        var items = sale.Items.Select(i => new ReceiptItemLine(i.ProductName, Trim(i.Quantity), Money(i.UnitPrice), Money(i.LineTotal))).ToList();

        var totals = new List<ReceiptTotalLine> { new(l.Subtotal, Money(sale.Subtotal)) };
        var discount = sale.LineDiscounts + sale.InvoiceDiscount;
        if (discount > 0)
        {
            totals.Add(new ReceiptTotalLine(l.Discount, "-" + Money(discount)));
        }

        if (sale.TaxAmount > 0)
        {
            totals.Add(new ReceiptTotalLine($"{l.Tax} {Trim(sale.TaxRate)}%", Money(sale.TaxAmount)));
        }

        totals.Add(new ReceiptTotalLine($"{l.Total} ({settings.CurrencySymbol})", Money(sale.Total), true));
        totals.Add(new ReceiptTotalLine(l.Paid, Money(sale.Payments.Sum(p => p.Amount))));
        if (sale.ChangeGiven > 0)
        {
            totals.Add(new ReceiptTotalLine(l.Change, Money(sale.ChangeGiven)));
        }

        var footer = new List<string>();
        AddIfAny(footer, settings.ReceiptFooter);
        return new ReceiptDocument(l.Invoice, header, info, items, totals, footer, arabic, [l.Item, l.Qty, l.Price, l.Total]);
    }

    public static ReceiptDocument Test(BusinessSettingsDto settings, bool arabic, DateTime nowLocal)
    {
        var l = arabic ? Arabic : English;
        return new ReceiptDocument(
            l.TestTitle,
            [settings.BusinessName],
            [l.TestTitle, nowLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)],
            [new ReceiptItemLine("Arabic / عربي", "1", "10.00", "10.00")],
            [new ReceiptTotalLine(l.Total, "10.00", true)],
            [l.TestBody],
            arabic,
            [l.Item, l.Qty, l.Price, l.Total]);
    }

    private static string Trim(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);

    private static void AddIfAny(List<string> list, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            list.Add(value.Trim());
        }
    }
}
