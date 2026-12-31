using POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;
using POS.Application.Modules.Settings.Queries.GetBusinessSettings;
using POS.Domain.Catalog;
using POS.Domain.Sales;
using POS.Domain.Settings;
using POS.UnitTests.Support;

namespace POS.UnitTests;

public sealed class GeneralSettingsOptionsTests
{
    [Fact]
    public async Task UpdateBusinessSettings_persists_general_settings_options()
    {
        await using var app = await TestApp.CreateAsync();

        var result = await app.Sender.Send(new UpdateBusinessSettingsCommand(
            "مطعم التجربة",
            14m,
            "شكراً لزيارتكم",
            "ج.م",
            "INV",
            50m,
            false,
            null,
            null,
            null,
            true,
            "EGP",
            false,
            2,
            WorkMode.Shifts,
            PriceTier.Tier1,
            true,
            true,
            12m,
            DefaultKitchenPrepMinutes: 35,
            CustomerReceiptLang: "en",
            KitchenReceiptLang: "ar",
            ChooseOrderTypeFirst: true,
            UseSalesByBarcode: false,
            RequireVoidReason: false,
            RequireReturnReason: true,
            PricesIncludeTax: true,
            CalcServiceAfterDiscount: false,
            CalcTaxAfterDiscount: false,
            PrintOrderAfterVoid: true,
            PrintSummaryAfterClose: false,
            DeliveryMandatoryCollection: true));

        Assert.True(result.IsSuccess);

        var loaded = (await app.Sender.Send(new GetBusinessSettingsQuery())).Value!;
        Assert.Equal(35, loaded.DefaultKitchenPrepMinutes);
        Assert.Equal("en", loaded.CustomerReceiptLang);
        Assert.Equal("ar", loaded.KitchenReceiptLang);
        Assert.True(loaded.ChooseOrderTypeFirst);
        Assert.False(loaded.UseSalesByBarcode);
        Assert.False(loaded.RequireVoidReason);
        Assert.True(loaded.RequireReturnReason);
        Assert.True(loaded.PricesIncludeTax);
        Assert.False(loaded.CalcServiceAfterDiscount);
        Assert.False(loaded.CalcTaxAfterDiscount);
        Assert.True(loaded.PrintOrderAfterVoid);
        Assert.False(loaded.PrintSummaryAfterClose);
        Assert.True(loaded.DeliveryMandatoryCollection);
    }

    [Fact]
    public async Task UpdateBusinessSettings_rejects_invalid_kitchen_minutes_or_language()
    {
        await using var app = await TestApp.CreateAsync();

        var badMinutes = await app.Sender.Send(new UpdateBusinessSettingsCommand(
            "Test", 14m, null, DefaultKitchenPrepMinutes: 0));
        Assert.False(badMinutes.IsSuccess);

        var badLang = await app.Sender.Send(new UpdateBusinessSettingsCommand(
            "Test", 14m, null, CustomerReceiptLang: "fr"));
        Assert.False(badLang.IsSuccess);
    }

    [Fact]
    public void SaleTotals_supports_tax_inclusive_and_pre_discount_rules()
    {
        var lines = new[] { new PricedLine(1m, 114m, 14m, null) };

        var inclusive = SaleTotals.Calculate(
            lines,
            invoiceDiscount: 0m,
            taxRatePercent: 14m,
            serviceChargePercent: 10m,
            taxEnabled: true,
            pricesIncludeTax: true,
            calcTaxAfterDiscount: true,
            calcServiceAfterDiscount: false);

        Assert.Equal(100m, inclusive.Subtotal - inclusive.LineDiscounts);
        Assert.Equal(12.28m, inclusive.Tax);
        Assert.Equal(11.40m, inclusive.ServiceCharge);
        Assert.Equal(111.40m, inclusive.Total);

        var preDiscountTax = SaleTotals.Calculate(
            lines,
            invoiceDiscount: 0m,
            taxRatePercent: 14m,
            serviceChargePercent: 0m,
            taxEnabled: true,
            pricesIncludeTax: false,
            calcTaxAfterDiscount: false,
            calcServiceAfterDiscount: true);

        Assert.Equal(15.96m, preDiscountTax.Tax);
        Assert.Equal(115.96m, preDiscountTax.Total);
    }

    [Fact]
    public void Sale_Void_allows_empty_reason_only_when_not_required()
    {
        var sale = Sale.Create(
            shiftId: 1,
            cashierUserId: Guid.NewGuid(),
            cashierName: "cashier",
            customerId: null,
            warehouseId: 1,
            lines: [new SaleLineInput(1, "Item", "SKU-1", "قطعة", 1m, 100m, 50m, 0m, null)],
            invoiceDiscount: 0m,
            taxRatePercent: 0m,
            tender: new SaleTender(100m, 0m, 0m),
            invoicePrefix: "INV",
            taxEnabled: false);

        Assert.Throws<POS.Domain.Common.DomainException>(() => sale.Void(null, "cashier", requireReason: true));
        sale.Void(null, "cashier", requireReason: false);
        Assert.True(sale.IsVoided);
    }

    [Fact]
    public void KitchenFromTableOrderItems_includes_target_prep_minutes_when_specified()
    {
        var order = new POS.Application.Modules.Restaurant.TableOrderDto(
            1, 2, "T-1", 1, "Cashier", null, 1, 10, DateTime.UtcNow, null,
            [new POS.Application.Modules.Restaurant.TableOrderItemInput(1, "Burger", "SKU-1", 1m, 100m, 0m, null, true)],
            "الدور الأول");

        var doc = POS.Application.Modules.Printing.ReceiptDocumentFactory.KitchenFromTableOrderItems(
            order, order.Items, arabic: false, prepMinutes: 25);

        Assert.Contains(doc.Info, line => line.Contains("25 min", StringComparison.Ordinal));
    }
}
