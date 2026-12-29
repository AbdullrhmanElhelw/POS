using System.Text;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Infrastructure.Catalog;
using POS.Web.Import;

namespace POS.Web.Endpoints;

/// <summary>Serves product pictures to signed-in users. Only plain file names are accepted.</summary>
public static class MediaEndpoints
{
    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
    };

    public static IEndpointRouteBuilder MapMediaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/media/products/{fileName}", (string fileName, FileProductImageStore store) =>
        {
            var safeName = Path.GetFileName(fileName);
            if (safeName != fileName || !ContentTypes.TryGetValue(Path.GetExtension(safeName), out var contentType))
            {
                return Results.NotFound();
            }

            var path = Path.Combine(store.Directory, safeName);
            return File.Exists(path)
                ? Results.File(File.OpenRead(path), contentType, enableRangeProcessing: false)
                : Results.NotFound();
        }).RequireAuthorization();

        endpoints.MapGet("/products/import-template.csv", () =>
            Results.File(new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(ProductImportReader.Template())).ToArray(),
                "text/csv", "products-template.csv")).RequireAuthorization();

        endpoints.MapGet("/catalog/lookups/import-template/{kind}.xlsx", (string kind) =>
        {
            if (!Enum.TryParse<LookupKind>(kind, ignoreCase: true, out var parsed))
            {
                return Results.NotFound();
            }

            var bytes = LookupImportReader.BuildExcelTemplate(parsed);
            return Results.File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{parsed.ToString().ToLowerInvariant()}-template.xlsx");
        }).RequireAuthorization();

        return endpoints;
    }
}
