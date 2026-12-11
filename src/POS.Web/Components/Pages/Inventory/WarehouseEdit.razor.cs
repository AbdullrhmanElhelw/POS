using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Inventory.Warehouses.Queries.GetWarehouse;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Inventory;

public partial class WarehouseEdit
{
    private WarehouseFormModel? _model;
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _saving;

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Title => L[Id is null ? "Warehouses.New" : "Warehouses.EditTitle"];

    protected override async Task ParametersChangedAsync()
    {
        if (Id is null)
        {
            _model = new WarehouseFormModel();
            return;
        }

        var warehouse = await Sender.Send(new GetWarehouseQuery(Id.Value));
        _notFound = !warehouse.IsSuccess;
        _model = warehouse.Value is null ? null : WarehouseFormModel.From(warehouse.Value);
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
                Navigation.NavigateTo("inventory/warehouses");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
