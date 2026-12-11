using System.Globalization;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Catalog.Products.Queries.SearchProducts;
using POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;
using POS.Application.Modules.Reports.Queries.ProfitReport;
using POS.Application.Modules.Reports.Queries.SalesReport;
using POS.Application.Modules.Reports.Queries.StockReport;
using POS.Web.Export;
using POS.Web.Security;

namespace POS.Web.Endpoints;

/// <summary>
/// CSV, Excel and PDF downloads at /export/{dataset}/{csv|xlsx|pdf}. Each one runs the same query as its page,
/// so the permission checks and filters are the same.
/// </summary>
public static class ExportEndpoints
{
    public static IEndpointRouteBuilder MapExportEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/export/{dataset}/{format}", async (
            string dataset,
            string format,
            HttpContext context,
            ISender sender,
            POS.Application.Modules.Settings.BusinessSettingsProvider businessSettings,
            ScopedUserAccessor user,
            IStringLocalizer<SharedResource> l,
            DateTime? from,
            DateTime? to) =>
        {
            if (!Enum.TryParse<ExportFormat>(format, ignoreCase: true, out var exportFormat))
            {
                return Results.NotFound();
            }

            user.User = context.User;
            var (start, end) = Period(from, to);
            var table = dataset.ToLowerInvariant() switch
            {
                "sales" => await SalesAsync(sender, l, start, end, context.RequestAborted),
                "expenses" => await ExpensesAsync(sender, l, start, end, context.RequestAborted),
                "stock" => await StockAsync(sender, l, context.RequestAborted),
                "products" => await ProductsAsync(sender, l, context.RequestAborted),
                "profit" => await ProfitAsync(sender, l, start, end, context.RequestAborted),
                _ => null,
            };

            if (table is null)
            {
                return IsKnown(dataset) ? Results.Forbid() : Results.NotFound();
            }

            var rtl = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
            var footer = $"{l["App.Name"]} - {DateTime.Now:yyyy-MM-dd HH:mm}";
            var decimals = (await businessSettings.GetAsync(context.RequestAborted)).CurrencyDecimals;
            return ExportResults.File(table, exportFormat, $"{dataset}-{DateTime.Now:yyyyMMdd}", rtl, footer, decimals);
        }).RequireAuthorization();

        return endpoints;
    }

    private static bool IsKnown(string dataset) =>
        dataset.ToLowerInvariant() is "sales" or "expenses" or "stock" or "products" or "profit";

    private static async Task<TableExport?> SalesAsync(ISender sender, IStringLocalizer<SharedResource> l, DateTime start, DateTime end, CancellationToken ct)
    {
        var result = await sender.Send(new SalesReportQuery(start, end), ct);
        return result.Value is null
            ? null
            : TableExport.Create(
                $"{l["Reports.Tab.Sales"]} {start:yyyy-MM-dd} / {end:yyyy-MM-dd}",
                [l["Export.Date"], l["Export.Invoices"], l["Export.Total"]],
                result.Value.Daily.Select(d => new object?[] { d.Date, d.InvoiceCount, d.Total }));
    }

    private static async Task<TableExport?> ExpensesAsync(ISender sender, IStringLocalizer<SharedResource> l, DateTime start, DateTime end, CancellationToken ct)
    {
        var result = await sender.Send(new SearchExpensesQuery { From = start, To = end, PageSize = SearchExpensesQuery.MaxPageSize }, ct);
        return result.Value is null
            ? null
            : TableExport.Create(
                $"{l["Nav.Expenses"]} {start:yyyy-MM-dd} / {end:yyyy-MM-dd}",
                [l["Export.Date"], l["Export.Category"], l["Export.Description"], l["Export.Method"], l["Export.User"], l["Export.Amount"]],
                result.Value.Page.Items.Select(e => new object?[] { e.ExpenseDate, e.CategoryName, e.Description, e.Method.ToString(), e.UserName, e.Amount }));
    }

    private static async Task<TableExport?> StockAsync(ISender sender, IStringLocalizer<SharedResource> l, CancellationToken ct)
    {
        var result = await sender.Send(new StockReportQuery(), ct);
        return result.Value is null
            ? null
            : TableExport.Create(
                l["Nav.Stock"],
                [l["Export.Product"], l["Export.Sku"], l["Export.Quantity"], l["Export.UnitCost"], l["Export.Value"]],
                result.Value.Items.Select(i => new object?[] { i.ProductName, i.Sku, i.Quantity, i.UnitCost, i.Value }));
    }

    private static async Task<TableExport?> ProductsAsync(ISender sender, IStringLocalizer<SharedResource> l, CancellationToken ct)
    {
        var rows = new List<object?[]>();
        for (var page = 1; ; page++)
        {
            var result = await sender.Send(new SearchProductsQuery { Page = page, PageSize = SearchProductsQuery.MaxPageSize }, ct);
            if (result.Value is null)
            {
                return null;
            }

            rows.AddRange(result.Value.Items.Select(p => new object?[]
            {
                p.Name, p.Sku, p.Barcode, p.CategoryName, p.BrandName, p.UnitSymbol, p.PurchaseCost, p.SellingPrice, p.MinimumStock,
            }));
            if (page * result.Value.PageSize >= result.Value.TotalCount)
            {
                break;
            }
        }

        return TableExport.Create(
            l["Products.Title"],
            [l["Export.Product"], l["Export.Sku"], l["Products.Field.Barcode"], l["Export.Category"], l["Export.Brand"], l["Export.Unit"], l["Export.UnitCost"], l["Products.Field.SellingPrice"], l["Products.Field.MinimumStock"]],
            rows);
    }

    private static async Task<TableExport?> ProfitAsync(ISender sender, IStringLocalizer<SharedResource> l, DateTime start, DateTime end, CancellationToken ct)
    {
        var result = await sender.Send(new ProfitReportQuery(start, end), ct);
        if (result.Value is not { } p)
        {
            return null;
        }

        return TableExport.Create(
            $"{l["Reports.Tab.Profit"]} {start:yyyy-MM-dd} / {end:yyyy-MM-dd}",
            [l["Export.Item"], l["Export.Amount"]],
            [
                [l["Export.Revenue"].Value, p.Revenue],
                [l["Export.Cogs"].Value, p.CostOfGoods],
                [l["Export.GrossProfit"].Value, p.GrossProfit],
                [l["Export.Expenses"].Value, p.Expenses],
                [l["Export.NetProfit"].Value, p.NetProfit],
            ]);
    }

    private static (DateTime From, DateTime To) Period(DateTime? from, DateTime? to)
    {
        var end = (to ?? DateTime.Today).Date;
        return ((from ?? new DateTime(end.Year, end.Month, 1)).Date, end);
    }
}
