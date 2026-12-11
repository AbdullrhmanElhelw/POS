using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Identity.Users.Commands.ChangeMyPassword;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Account;

public partial class Profile
{
    private ChangePasswordFormModel _model = new();
    private IReadOnlyList<string> _errors = [];
    private bool _saving;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    private async Task SaveAsync()
    {
        _saving = true;
        var result = await Sender.Send(new ChangeMyPasswordCommand(_model.CurrentPassword, _model.NewPassword));
        _saving = false;
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            Toasts.Success(L["Profile.Password.Changed"]);
            _model = new ChangePasswordFormModel();
        }
    }
}
