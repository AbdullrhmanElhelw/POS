using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Customers;
using POS.Application.Modules.Customers.Customers.Queries.GetCustomer;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Customers;

public partial class CustomerPay
{
    private readonly CustomerPaymentFormModel _model = new();
    private CustomerDto? _customer;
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
        var customer = await Sender.Send(new GetCustomerQuery(Id));
        _notFound = !customer.IsSuccess;
        _customer = customer.Value;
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
                Navigation.NavigateTo($"customers/{Id}");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
