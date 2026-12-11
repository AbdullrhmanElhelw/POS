using System.Globalization;
using Microsoft.Extensions.Caching.Memory;
using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Application.Modules.Catalog.Lookups;
using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Domain.Catalog;

namespace POS.Application.Modules.Catalog.Products.Import;

public sealed class ImportProductsCommandHandler(
    ICatalogRepository catalog,
    ILookupRepository lookups,
    IUnitOfWork unitOfWork,
    IMemoryCache cache)
    : IRequestHandler<ImportProductsCommand, Result<ProductImportResult>>
{
    public const string TooManyRows = "Import.TooManyRows";
    public const string NoRows = "Import.NoRows";
    public const string SkuInFile = "Import.Error.SkuInFile";
    public const string BarcodeInFile = "Import.Error.BarcodeInFile";
    public const string BarcodeExists = "Import.Error.BarcodeExists";
    public const string BadNumber = "Import.Error.BadNumber";
    public const string CategoryMissing = "Import.Error.CategoryMissing";
    public const string UnitMissing = "Import.Error.UnitMissing";

    public async Task<Result<ProductImportResult>> Handle(ImportProductsCommand request, CancellationToken cancellationToken)
    {
        if (request.Rows.Count == 0)
        {
            return Result<ProductImportResult>.Failure(NoRows);
        }

        if (request.Rows.Count > ImportProductsCommand.MaxRows)
        {
            return Result<ProductImportResult>.Failure(TooManyRows);
        }

        var checkedRows = await CheckRowsAsync(request.Rows, cancellationToken);
        if (request.Commit && checkedRows.Any(r => r.Status == ProductImportStatus.Ready))
        {
            await CreateAsync(checkedRows, cancellationToken);
        }

        var results = checkedRows.Select(r => r.Result).ToList();
        return Result<ProductImportResult>.Success(new ProductImportResult(results, request.Commit));
    }

    private async Task<List<CheckedRow>> CheckRowsAsync(IReadOnlyList<ProductImportRow> rows, CancellationToken ct)
    {
        var output = new List<CheckedRow>(rows.Count);
        var skus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var barcodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in rows)
        {
            var sku = row.Sku?.Trim() ?? string.Empty;
            var name = row.Name?.Trim() ?? string.Empty;
            var barcode = string.IsNullOrWhiteSpace(row.Barcode) ? null : row.Barcode.Trim();
            var error = await ValidateAsync(row, name, sku, barcode, skus, barcodes, ct);
            var status = error is null ? ProductImportStatus.Ready : ProductImportStatus.Invalid;
            if (error == CatalogErrors.SkuDuplicate)
            {
                status = ProductImportStatus.Skipped;
            }

            output.Add(new CheckedRow(row, new ProductImportRowResult(row.RowNumber, sku, name, status, error)));
        }

        return output;
    }

    private async Task<string?> ValidateAsync(
        ProductImportRow row,
        string name,
        string sku,
        string? barcode,
        HashSet<string> skus,
        HashSet<string> barcodes,
        CancellationToken ct)
    {
        if (name.Length == 0)
        {
            return CatalogErrors.NameRequired;
        }

        if (name.Length > Product.NameMaxLength)
        {
            return CatalogErrors.NameTooLong;
        }

        if (sku.Length == 0)
        {
            return CatalogErrors.SkuRequired;
        }

        if (sku.Length > Product.SkuMaxLength)
        {
            return CatalogErrors.SkuTooLong;
        }

        if (string.IsNullOrWhiteSpace(row.Category))
        {
            return CategoryMissing;
        }

        if (string.IsNullOrWhiteSpace(row.Unit))
        {
            return UnitMissing;
        }

        if (barcode is { Length: > Product.BarcodeMaxLength })
        {
            return CatalogErrors.BarcodeTooLong;
        }

        if (row.Description is { Length: > Product.DescriptionMaxLength })
        {
            return CatalogErrors.DescriptionTooLong;
        }

        if (Number(row.PurchaseCost) is null || Number(row.SellingPrice) is null || Number(row.MinimumStock) is null)
        {
            return BadNumber;
        }

        if (Number(row.PurchaseCost) < 0 || Number(row.SellingPrice) < 0 || Number(row.MinimumStock) < 0)
        {
            return BadNumber;
        }

        if (!skus.Add(sku))
        {
            return SkuInFile;
        }

        if (barcode is not null && !barcodes.Add(barcode))
        {
            return BarcodeInFile;
        }

        if (await catalog.SkuExistsAsync(sku, null, ct))
        {
            return CatalogErrors.SkuDuplicate;
        }

        return barcode is not null && await catalog.BarcodeExistsAsync(barcode, null, ct) ? BarcodeExists : null;
    }

    private async Task CreateAsync(List<CheckedRow> rows, CancellationToken ct)
    {
        var ready = rows.Where(r => r.Status == ProductImportStatus.Ready).Select(r => r.Row).ToList();
        await EnsureLookupsAsync(LookupKind.Category, ready.Select(r => r.Category), ct);
        await EnsureLookupsAsync(LookupKind.Brand, ready.Select(r => r.Brand), ct);
        await EnsureLookupsAsync(LookupKind.Unit, ready.Select(r => r.Unit), ct);
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(GetCatalogLookupsQueryHandler.CacheKey);

        var ids = new Dictionary<LookupKind, Dictionary<string, int>>
        {
            [LookupKind.Category] = await IdsAsync(LookupKind.Category, ct),
            [LookupKind.Brand] = await IdsAsync(LookupKind.Brand, ct),
            [LookupKind.Unit] = await IdsAsync(LookupKind.Unit, ct),
        };

        foreach (var row in ready)
        {
            int? brandId = string.IsNullOrWhiteSpace(row.Brand) ? null : ids[LookupKind.Brand][row.Brand.Trim()];
            catalog.AddProduct(Product.Create(
                row.Name.Trim(),
                row.Sku.Trim(),
                string.IsNullOrWhiteSpace(row.Barcode) ? null : row.Barcode.Trim(),
                string.IsNullOrWhiteSpace(row.Description) ? null : row.Description.Trim(),
                ids[LookupKind.Category][row.Category.Trim()],
                brandId,
                ids[LookupKind.Unit][row.Unit.Trim()],
                Number(row.PurchaseCost) ?? 0,
                Number(row.SellingPrice) ?? 0,
                Number(row.MinimumStock) ?? 0));
        }

        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task EnsureLookupsAsync(LookupKind kind, IEnumerable<string?> names, CancellationToken ct)
    {
        var existing = (await lookups.ListAsync(kind, ct)).Select(r => r.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n!.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (existing.Add(name))
            {
                await lookups.SaveAsync(kind, null, name, kind == LookupKind.Unit ? Symbol(name) : null, ct);
            }
        }
    }

    private async Task<Dictionary<string, int>> IdsAsync(LookupKind kind, CancellationToken ct) =>
        (await lookups.ListAsync(kind, ct)).GroupBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

    private static string Symbol(string name) =>
        name.Length <= Unit.SymbolMaxLength ? name : name[..Unit.SymbolMaxLength];

    /// <summary>Empty cells count as zero. Accepts a dot or comma as the decimal mark.</summary>
    private static decimal? Number(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var normalized = text.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;
    }

    private sealed record CheckedRow(ProductImportRow Row, ProductImportRowResult Result)
    {
        public ProductImportStatus Status => Result.Status;
    }
}
