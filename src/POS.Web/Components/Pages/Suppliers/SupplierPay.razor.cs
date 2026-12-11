using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Suppliers.Queries.GetSupplier;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Suppliers;

public partial class SupplierPay
{
    private readonly SupplierPaymentFormModel _model = new();
    private SupplierDto? _supplier;
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _saving;

    [Parameter]
    public int Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    protected override async Task ParametersChangedAsync()
    {
        var supplier = await Sender.Send(new GetSupplierQuery(Id));
        _notFound = !supplier.IsSuccess;
        _supplier = supplier.Value;
    }

    private async Task SaveAsync()
    {
        if (_saving)
        {
            return;
        }

        _saving = true;
        try
        {
            var result = await Sender.Send(_model.ToCommand(Id));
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
