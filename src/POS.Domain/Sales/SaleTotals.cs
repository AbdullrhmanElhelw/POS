namespace POS.Domain.Sales;

/// <summary>
/// The one place where sale totals are calculated. Both the sale itself and the POS screen preview use it,
/// so the cashier always sees the same numbers the server will compute.
/// </summary>
public sealed record SaleTotals(
    decimal Subtotal,
    decimal LineDiscounts,
    decimal InvoiceDiscount,
    decimal Tax,
    decimal Total,
    decimal ServiceCharge = 0m)
{
    public static SaleTotals Calculate(
        IEnumerable<PricedLine> lines,
        decimal invoiceDiscount,
        decimal taxRatePercent,
        decimal serviceChargePercent = 0m,
        bool taxEnabled = true,
        bool pricesIncludeTax = false,
        bool calcTaxAfterDiscount = true,
        bool calcServiceAfterDiscount = true)
    {
        var list = lines.ToList();
        var subtotal = Round(list.Sum(l => l.Quantity * l.UnitPrice));
        var lineDiscounts = Round(list.Sum(l => l.Discount));
        var net = subtotal - lineDiscounts - invoiceDiscount;
        var lineNets = list.Select(l => l.Quantity * l.UnitPrice - l.Discount).ToList();
        var netSum = lineNets.Sum();
        var taxRaw = 0m;
        if (taxEnabled)
        {
            for (var i = 0; i < list.Count; i++)
            {
                var rate = list[i].TaxRatePercent ?? taxRatePercent;
                if (rate <= 0m)
                {
                    continue;
                }

                var share = netSum > 0 ? invoiceDiscount * lineNets[i] / netSum : 0m;
                var taxableBase = calcTaxAfterDiscount
                    ? Math.Max(0m, lineNets[i] - share)
                    : list[i].Quantity * list[i].UnitPrice;

                taxRaw += pricesIncludeTax
                    ? taxableBase * rate / (100m + rate)
                    : taxableBase * rate / 100m;
            }
        }

        var tax = Round(taxRaw);
        var serviceBase = calcServiceAfterDiscount ? net : subtotal;
        var serviceCharge = serviceChargePercent > 0m && serviceBase > 0m
            ? Round(serviceBase * serviceChargePercent / 100m)
            : 0m;

        var grandTotal = pricesIncludeTax ? net + serviceCharge : net + tax + serviceCharge;
        return new SaleTotals(subtotal, lineDiscounts, invoiceDiscount, tax, grandTotal, serviceCharge);
    }

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
