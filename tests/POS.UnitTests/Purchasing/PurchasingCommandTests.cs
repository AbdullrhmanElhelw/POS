using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Purchasing.Orders.Commands.ApprovePurchaseOrder;
using POS.Application.Modules.Purchasing.Orders.Commands.CreatePurchaseOrder;
using POS.Application.Modules.Purchasing.Orders.Commands.ReceivePurchaseOrder;
using POS.Application.Modules.Purchasing.Orders.Queries.GetPurchaseOrder;
using POS.Application.Modules.Purchasing.Suppliers.Commands.CreateSupplier;
using POS.Application.Modules.Purchasing.Suppliers.Commands.RecordSupplierPayment;
using POS.Application.Modules.Purchasing.Suppliers.Queries.GetSupplier;
using POS.Domain.Identity;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;
using POS.UnitTests.Support;

namespace POS.UnitTests.Purchasing;

public class PurchasingCommandTests : IAsyncLifetime
{
    private TestApp _app = null!;
    private int _productId;
    private int _supplierId;

    public async Task InitializeAsync()
    {
        _app = await TestApp.CreateAsync();
        _productId = (await _app.Sender.Send(new CreateProductCommand { Name = "سكر", Sku = "SUG", CategoryId = 1, UnitId = 1 })).Value;
        _supplierId = (await _app.Sender.Send(new CreateSupplierCommand { Name = "مورد 1" })).Value;
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    private async Task<int> CreateApprovedOrder(decimal quantity = 10, decimal cost = 4)
    {
        var id = (await _app.Sender.Send(new CreatePurchaseOrderCommand
        {
            SupplierId = _supplierId,
            WarehouseId = 1,
            Lines = [new PurchaseOrderLineInput(_productId, quantity, cost)],
        })).Value;
        await _app.Sender.Send(new ApprovePurchaseOrderCommand(id));
        return id;
    }

    private async Task<decimal> StockInMain()
    {
        await using var db = _app.NewContext();
        return await db.StockBalances.Where(b => b.WarehouseId == 1).Select(b => b.Quantity).FirstOrDefaultAsync();
    }

    [Fact]
    public async Task Creating_an_order_validates_supplier_warehouse_and_products()
    {
        var result = await _app.Sender.Send(new CreatePurchaseOrderCommand
        {
            SupplierId = 999, WarehouseId = 999, Lines = [new PurchaseOrderLineInput(999, 1, 1)],
        });

        Assert.False(result.IsSuccess);
        Assert.Contains(PurchasingErrors.SupplierNotFound, result.Errors);
        Assert.Contains(InventoryErrors.WarehouseNotFound, result.Errors);
        Assert.Contains(InventoryErrors.ProductNotFound, result.Errors);
    }

    [Fact]
    public async Task Receiving_raises_stock_and_what_we_owe_and_supports_partial_deliveries()
    {
        var orderId = await CreateApprovedOrder(10, 4);

        var first = await _app.Sender.Send(new ReceivePurchaseOrderCommand
        {
            OrderId = orderId, SupplierInvoiceNumber = "INV-7", Lines = [new ReceivedLineInput(_productId, 6)],
        });

        Assert.True(first.IsSuccess);
        Assert.Equal(6, await StockInMain());
        Assert.Equal(24, (await _app.Sender.Send(new GetSupplierQuery(_supplierId))).Value!.Payable);
        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, (await _app.Sender.Send(new GetPurchaseOrderQuery(orderId))).Value!.Status);

        var second = await _app.Sender.Send(new ReceivePurchaseOrderCommand
        {
            OrderId = orderId, Lines = [new ReceivedLineInput(_productId, 4)],
        });

        Assert.True(second.IsSuccess);
        Assert.Equal(10, await StockInMain());
        Assert.Equal(40, (await _app.Sender.Send(new GetSupplierQuery(_supplierId))).Value!.Payable);
        Assert.Equal(PurchaseOrderStatus.Received, (await _app.Sender.Send(new GetPurchaseOrderQuery(orderId))).Value!.Status);
    }

    [Fact]
    public async Task Over_receiving_is_rejected_and_leaves_stock_untouched()
    {
        var orderId = await CreateApprovedOrder(5);

        var result = await _app.Sender.Send(new ReceivePurchaseOrderCommand
        {
            OrderId = orderId, Lines = [new ReceivedLineInput(_productId, 6)],
        });

        Assert.False(result.IsSuccess);
        Assert.Contains(PurchasingErrors.ReceiveTooMuch, result.Errors);
        Assert.Equal(0, await StockInMain());
    }

    [Fact]
    public async Task A_draft_order_cannot_be_received()
    {
        var id = (await _app.Sender.Send(new CreatePurchaseOrderCommand
        {
            SupplierId = _supplierId, WarehouseId = 1, Lines = [new PurchaseOrderLineInput(_productId, 1, 1)],
        })).Value;

        var result = await _app.Sender.Send(new ReceivePurchaseOrderCommand { OrderId = id, Lines = [new ReceivedLineInput(_productId, 1)] });

        Assert.Contains(PurchasingErrors.OrderWrongStatus, result.Errors);
    }

    [Fact]
    public async Task Payments_lower_the_balance_and_cannot_exceed_it()
    {
        var orderId = await CreateApprovedOrder(10, 4);
        await _app.Sender.Send(new ReceivePurchaseOrderCommand { OrderId = orderId, Lines = [new ReceivedLineInput(_productId, 10)] });

        var tooMuch = await _app.Sender.Send(new RecordSupplierPaymentCommand { SupplierId = _supplierId, Amount = 41 });
        var ok = await _app.Sender.Send(new RecordSupplierPaymentCommand { SupplierId = _supplierId, Amount = 15, Method = "نقدي" });

        Assert.Contains(PurchasingErrors.PaymentExceedsBalance, tooMuch.Errors);
        Assert.True(ok.IsSuccess);
        Assert.Equal(25, (await _app.Sender.Send(new GetSupplierQuery(_supplierId))).Value!.Payable);
    }

    [Fact]
    public async Task Users_without_the_permission_are_refused()
    {
        _app.User.Permissions = [Permissions.PurchasesView];

        var create = await _app.Sender.Send(new CreateSupplierCommand { Name = "x" });
        var approve = await _app.Sender.Send(new ApprovePurchaseOrderCommand(1));

        Assert.False(create.IsSuccess);
        Assert.False(approve.IsSuccess);
    }
}
