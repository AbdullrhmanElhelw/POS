using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Lookups;
using Microsoft.AspNetCore.Components.Forms;
using POS.Application.Modules.Catalog.Products.Commands.CreateProduct;
using POS.Application.Modules.Catalog.Products.Commands.SetProductImage;
using POS.Application.Modules.Catalog.Products.Commands.UpdateProduct;
using POS.Application.Modules.Catalog.Products.Queries.GetProduct;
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

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Margin => _model is { SellingPrice: > 0 } m
        ? $"{m.SellingPrice - m.PurchaseCost:N2} ({(m.SellingPrice - m.PurchaseCost) / m.SellingPrice:P0})"
        : "-";

    private string Title => L[Id is null ? "Products.New" : "Products.EditTitle"];

    protected override async Task ParametersChangedAsync()
    {
        var lookups = await Sender.Send(new GetCatalogLookupsQuery());
        _lookups = lookups.Value ?? _lookups;

        if (Id is null)
        {
            _model = new ProductFormModel();
            return;
        }

        var product = await Sender.Send(new GetProductQuery(Id.Value));
        _notFound = !product.IsSuccess;
        _errors = product.IsSuccess ? [] : product.Errors;
        _model = product.Value is null ? null : ProductFormModel.From(product.Value);
        _imageFileName = product.Value?.ImageFileName;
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
            var result = Id is { } id
                ? await Sender.Send(_model.ToUpdateCommand(id))
                : await Sender.Send(_model.ToCreateCommand());

            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                Navigation.NavigateTo("products");
            }
        }
        finally
        {
            _saving = false;
        }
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
