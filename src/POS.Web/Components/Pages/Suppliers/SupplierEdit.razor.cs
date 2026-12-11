using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Purchasing.Suppliers.Queries.GetSupplier;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Suppliers;

public partial class SupplierEdit
{
    private SupplierFormModel? _model;
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _saving;

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Title => L[Id is null ? "Suppliers.New" : "Suppliers.EditTitle"];

    protected override async Task ParametersChangedAsync()
    {
        if (Id is null)
        {
            _model = new SupplierFormModel();
            return;
        }

        var supplier = await Sender.Send(new GetSupplierQuery(Id.Value));
        _notFound = !supplier.IsSuccess;
        _model = supplier.Value is null ? null : SupplierFormModel.From(supplier.Value);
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
                Navigation.NavigateTo("suppliers");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
