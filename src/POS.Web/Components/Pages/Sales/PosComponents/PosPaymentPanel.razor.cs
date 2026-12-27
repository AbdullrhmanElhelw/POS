using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Domain.Sales;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public enum PosPayMethod { Cash, Card, Credit, Split }

public partial class PosPaymentPanel
{
    private static readonly decimal[] QuickCash = [50, 100, 200, 500];

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public SaleTotals Totals { get; set; } = default!;
    [Parameter] public decimal DeliveryFee { get; set; }
    [Parameter] public decimal InvoiceDiscount { get; set; }
    [Parameter] public EventCallback<decimal> InvoiceDiscountChanged { get; set; }
    [Parameter] public decimal GrandTotal { get; set; }
    [Parameter] public string Currency { get; set; } = string.Empty;

    [Parameter] public PosPayMethod Method { get; set; }
    [Parameter] public EventCallback<PosPayMethod> OnSetMethod { get; set; }

    [Parameter] public decimal Cash { get; set; }
    [Parameter] public EventCallback<decimal> CashChanged { get; set; }
    [Parameter] public decimal Change { get; set; }
    [Parameter] public EventCallback OnPayExact { get; set; }

    [Parameter] public decimal Card { get; set; }
    [Parameter] public EventCallback<decimal> CardChanged { get; set; }
    [Parameter] public decimal Credit { get; set; }
    [Parameter] public EventCallback<decimal> CreditChanged { get; set; }

    [Parameter] public OrderType OrderType { get; set; }
    [Parameter] public int TableId { get; set; }
    [Parameter] public bool IsCartEmpty { get; set; }
    [Parameter] public bool Saving { get; set; }
    [Parameter] public bool CanCheckout { get; set; }
    [Parameter] public string Hint { get; set; } = string.Empty;
    [Parameter] public bool HintIsProblem { get; set; }

    [Parameter] public EventCallback OnPrintKitchen { get; set; }
    [Parameter] public EventCallback OnCheckout { get; set; }
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
    [Parameter, EditorRequired] public Func<decimal, string> FormatNum { get; set; } = default!;

    private string MethodClass(PosPayMethod method) => method == Method ? "pos-method pos-method-on" : "pos-method";

    private static decimal ParseDecimal(ChangeEventArgs e) =>
        decimal.TryParse(e.Value?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
            ? Math.Max(0, parsed)
            : 0m;

    private Task OnDiscountChanged(ChangeEventArgs e) => InvoiceDiscountChanged.InvokeAsync(ParseDecimal(e));
    private Task OnCashChanged(ChangeEventArgs e) => CashChanged.InvokeAsync(ParseDecimal(e));
    private Task OnCardChanged(ChangeEventArgs e) => CardChanged.InvokeAsync(ParseDecimal(e));
    private Task OnCreditChanged(ChangeEventArgs e) => CreditChanged.InvokeAsync(ParseDecimal(e));
}
