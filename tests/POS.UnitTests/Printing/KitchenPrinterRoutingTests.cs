using Microsoft.Extensions.DependencyInjection;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Printing;
using POS.Application.Modules.Sales;
using POS.Domain.Sales;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests.Printing;

public class KitchenPrinterRoutingTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private IKitchenPrinterRoutingService _routing = null!;
    private int _productId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _routing = _app.Services.GetRequiredService<IKitchenPrinterRoutingService>();
        _productId = (await _app.Sender.Send(new CreateProductCommand
        {
            Name = "فرخة مشوية",
            Sku = "CHK",
            CategoryId = 1,
            UnitId = 1,
            PurchaseCost = 80,
            SellingPrice = 150,
        })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task ResolveProductTargets_routes_by_category_kitchen_or_product_level()
    {
        await _routing.SavePrinterAsync(null, "طابعة المشويات", PrinterMode.Network, "192.168.1.60:9100", 80, true);
        await _routing.SavePrinterAsync(null, "طابعة المطبخ", PrinterMode.Network, "192.168.1.61:9100", 80, true);
        await _routing.SavePrinterAsync(null, "طابعة الصنف", PrinterMode.Network, "192.168.1.62:9100", 80, true);

        var printers = await _routing.GetPrintersAsync();
        var catPrinter = printers.First(p => p.Name == "طابعة المشويات");
        var kitchenPrinter = printers.First(p => p.Name == "طابعة المطبخ");
        var productPrinter = printers.First(p => p.Name == "طابعة الصنف");

        await _routing.SaveCategoryRoutesAsync([new CategoryPrinterRouteInput(1, catPrinter.Id)]);
        await _routing.SaveKitchenAsync(null, "مطبخ المشويات", kitchenPrinter.Id, true, [1]);
        await _routing.SaveProductRoutesAsync([new ProductPrinterRouteInput(_productId, productPrinter.Id)]);

        var byCategory = await _routing.ResolveProductTargetsAsync([_productId], KitchenRoutingLevel.Category, null);
        var byKitchen = await _routing.ResolveProductTargetsAsync([_productId], KitchenRoutingLevel.Kitchen, null);
        var byProduct = await _routing.ResolveProductTargetsAsync([_productId], KitchenRoutingLevel.Product, null);

        Assert.Equal("192.168.1.60:9100", byCategory[_productId]!.Config.Target);
        Assert.Equal("192.168.1.61:9100", byKitchen[_productId]!.Config.Target);
        Assert.Equal("192.168.1.62:9100", byProduct[_productId]!.Config.Target);
        Assert.Equal("مطبخ المشويات", byKitchen[_productId]!.StationName);
    }

    [Fact]
    public void ReceiptDocumentFactory_uses_station_name_header_and_builds_backup_receipt()
    {
        var sale = new SaleDto(
            Id: 10,
            Number: "INV-0010",
            CreatedAtUtc: DateTime.UtcNow,
            ShiftId: 1,
            CashierName: "أحمد",
            CustomerId: null,
            CustomerName: null,
            WarehouseName: "الرئيسي",
            Subtotal: 150m,
            LineDiscounts: 0m,
            InvoiceDiscount: 0m,
            TaxRate: 0m,
            TaxAmount: 0m,
            Total: 150m,
            ChangeGiven: 0m,
            Status: SaleStatus.Completed,
            ReturnedTotal: 0m,
            Items: [new SaleItemDto(1, "فرخة مشوية", "CHK", "قطعة", 1m, 150m, 0m, 150m, 0m, "بدون توم")],
            Payments: [new SalePaymentDto(PaymentMethod.Cash, 150m)],
            Returns: [],
            ReceiptSequence: 10,
            OrderType: OrderType.DineIn,
            TableName: "الدور الأول - 3");

        var ticket = ReceiptDocumentFactory.KitchenFromSaleItems(sale, sale.Items, arabic: true, stationName: "مطبخ المشويات");
        var backup = ReceiptDocumentFactory.BackupFromSale(sale, arabic: true);

        Assert.Contains(ticket.Header, h => h.Contains("مطبخ المشويات"));
        Assert.Contains(backup.Header, h => h.Contains("تجميع") && h.Contains("10"));
        Assert.Contains(backup.Items, i => i.Name.Contains("فرخة مشوية"));
    }

    [Fact]
    public async Task PreviewSampleTickets_splits_stations_and_includes_backup_receipt_when_enabled()
    {
        var previews = await _routing.PreviewSampleTicketsAsync(KitchenRoutingLevel.Kitchen, printBackupReceipt: true, arabic: true);

        Assert.True(previews.Count >= 2);
        Assert.Contains(previews, p => p.IsBackupReceipt && p.Document.Header[0].Contains("تجميع"));
        Assert.Contains(previews, p => !p.IsBackupReceipt);
    }
}
