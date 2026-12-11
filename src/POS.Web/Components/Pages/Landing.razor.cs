using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Pages;

public partial class Landing
{
    private static readonly FeatureInfo[] Features =
    [
        new("Landing.Feature.Sales.Title", "Landing.Feature.Sales.Text", Soon: false),
        new("Landing.Feature.Catalog.Title", "Landing.Feature.Catalog.Text", Soon: false),
        new("Landing.Feature.Stock.Title", "Landing.Feature.Stock.Text", Soon: false),
        new("Landing.Feature.Purchasing.Title", "Landing.Feature.Purchasing.Text", Soon: false),
        new("Landing.Feature.Customers.Title", "Landing.Feature.Customers.Text", Soon: false),
        new("Landing.Feature.Shifts.Title", "Landing.Feature.Shifts.Text", Soon: false),
        new("Landing.Feature.Returns.Title", "Landing.Feature.Returns.Text", Soon: false),
        new("Landing.Feature.Expenses.Title", "Landing.Feature.Expenses.Text", Soon: false),
        new("Landing.Feature.Reports.Title", "Landing.Feature.Reports.Text", Soon: false),
        new("Landing.Feature.Security.Title", "Landing.Feature.Security.Text", Soon: false),
        new("Landing.Feature.Audit.Title", "Landing.Feature.Audit.Text", Soon: false),
        new("Landing.Feature.Languages.Title", "Landing.Feature.Languages.Text", Soon: false),
    ];

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;
}
