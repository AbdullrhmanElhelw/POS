using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomer;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Customers;

public partial class CustomerEdit
{
    private CustomerFormModel? _model;
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _saving;

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Title => L[Id is null ? "Customers.New" : "Customers.EditTitle"];

    protected override async Task ParametersChangedAsync()
    {
        if (Id is null)
        {
            _model = new CustomerFormModel();
            return;
        }

        var customer = await Sender.Send(new GetCustomerQuery(Id.Value));
        _notFound = !customer.IsSuccess;
        _model = customer.Value is null ? null : CustomerFormModel.From(customer.Value);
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
                Navigation.NavigateTo("customers");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
