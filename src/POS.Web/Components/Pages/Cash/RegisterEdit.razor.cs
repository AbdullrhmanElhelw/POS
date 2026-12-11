using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Cash.Registers.Queries.GetRegister;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Cash;

public partial class RegisterEdit
{
    private RegisterFormModel? _model;
    private IReadOnlyList<string> _errors = [];
    private bool _notFound;
    private bool _saving;

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string Title => L[Id is null ? "Registers.New" : "Registers.EditTitle"];

    protected override async Task ParametersChangedAsync()
    {
        if (Id is null)
        {
            _model = new RegisterFormModel();
            return;
        }

        var register = await Sender.Send(new GetRegisterQuery(Id.Value));
        _notFound = !register.IsSuccess;
        _model = register.Value is null ? null : RegisterFormModel.From(register.Value);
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
                Navigation.NavigateTo("cash/registers");
            }
        }
        finally
        {
            _saving = false;
        }
    }
}
