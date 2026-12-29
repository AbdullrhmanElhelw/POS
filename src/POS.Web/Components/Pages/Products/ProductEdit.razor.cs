using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups;
using Microsoft.AspNetCore.Components.Forms;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Commands.SetProductImage;
using POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;
using POS.Application.Modules.Catalog.Products.Queries.GetProduct;
using POS.Application.Modules.Printing;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Products;

public partial class ProductEdit
{
    private ProductFormModel? _model;
    private CatalogLookups _lookups = new([], [], []);
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _saving;
    private string? _imageFileName;
    private IReadOnlyList<KitchenPrinterDto> _printers = [];
    private int? _kitchenPrinterId;

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IKitchenPrinterRoutingService PrinterRouting { get; set; } = default!;

    private string Margin => _model is { SellingPrice: > 0 } m
        ? $"{m.SellingPrice - m.PurchaseCost:N2} ({(m.SellingPrice - m.PurchaseCost) / m.SellingPrice:P0})"
        : "-";

    private string Title => L[Id is null ? "Products.New" : "Products.EditTitle"];

    protected override async Task ParametersChangedAsync()
    {
        var lookups = await Sender.Send(new GetCatalogLookupsQuery());
        _lookups = lookups.Value ?? _lookups;
        _printers = (await PrinterRouting.GetPrintersAsync()).Where(p => p.IsActive).ToList();

        if (Id is null)
        {
            _model = new ProductFormModel();
            _kitchenPrinterId = null;
            return;
        }

        var product = await Sender.Send(new GetProductQuery(Id.Value));
        _notFound = !product.IsSuccess;
        _errors = product.IsSuccess ? [] : product.Errors;
        _model = product.Value is null ? null : ProductFormModel.From(product.Value);
        _imageFileName = product.Value?.ImageFileName;

        var routes = await PrinterRouting.GetProductRoutesAsync();
        _kitchenPrinterId = routes.FirstOrDefault(r => r.ProductId == Id.Value)?.KitchenPrinterId;
    }

    private async Task SaveAsync()
    {
        if (_model is null || _saving)
        {
            return;
        }

        _saving = true;
        try
        {
            if (Id is { } id)
            {
                var result = await Sender.Send(_model.ToUpdateCommand(id));
                _errors = result.Errors;
                if (result.IsSuccess)
                {
                    await SaveProductPrinterRouteAsync(id);
                    Toasts.Success(L["Common.Saved"]);
                    Navigation.NavigateTo("products");
                }
            }
            else
            {
                var result = await Sender.Send(_model.ToCreateCommand());
                _errors = result.Errors;
                if (result.IsSuccess)
                {
                    await SaveProductPrinterRouteAsync(result.Value);
                    Toasts.Success(L["Common.Saved"]);
                    Navigation.NavigateTo("products");
                }
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task SaveProductPrinterRouteAsync(int productId)
    {
        if (_printers.Count == 0 && _kitchenPrinterId is null)
        {
            return;
        }

        var current = await PrinterRouting.GetProductRoutesAsync();
        var updated = current
            .Where(r => r.ProductId != productId)
            .Select(r => new ProductPrinterRouteInput(r.ProductId, r.KitchenPrinterId))
            .ToList();

        if (_kitchenPrinterId is { } printerId && printerId > 0)
        {
            updated.Add(new ProductPrinterRouteInput(productId, printerId));
        }

        await PrinterRouting.SaveProductRoutesAsync(updated);
    }

    private async Task UploadImageAsync(InputFileChangeEventArgs args)
    {
        if (Id is not { } id)
        {
            return;
        }

        var file = args.File;
        using var stream = file.OpenReadStream(SetProductImageCommandHandler.MaxBytes + 1);
        using var buffer = new MemoryStream();
        try
        {
            await stream.CopyToAsync(buffer);
        }
        catch (IOException)
        {
            _errors = [POS.Domain.Catalog.CatalogErrors.ImageTooLarge];
            return;
        }

        var result = await Sender.Send(new SetProductImageCommand(id, buffer.ToArray(), file.ContentType));
        await AfterImageChangeAsync(result.Errors, id);
    }

    private async Task RemoveImageAsync()
    {
        if (Id is not { } id)
        {
            return;
        }

        var result = await Sender.Send(new SetProductImageCommand(id, null, null));
        await AfterImageChangeAsync(result.Errors, id);
    }

    private async Task AfterImageChangeAsync(IReadOnlyList<string> errors, int id)
    {
        _errors = errors;
        if (errors.Count == 0)
        {
            var product = await Sender.Send(new GetProductQuery(id));
            _imageFileName = product.Value?.ImageFileName;
            Toasts.Success(L["Common.Saved"]);
        }
    }
}
