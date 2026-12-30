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
        bool taxEnabled = true)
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
                var share = netSum > 0 ? invoiceDiscount * lineNets[i] / netSum : 0m;
                taxRaw += (lineNets[i] - share) * (list[i].TaxRatePercent ?? taxRatePercent) / 100m;
            }
        }

        var tax = Round(taxRaw);
        var serviceCharge = serviceChargePercent > 0m && net > 0m
            ? Round(net * serviceChargePercent / 100m)
            : 0m;

        return new SaleTotals(subtotal, lineDiscounts, invoiceDiscount, tax, net + tax + serviceCharge, serviceCharge);
    }

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
