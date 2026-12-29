using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Branches;
using POS.Application.Modules.Identity.Roles;
using POS.Application.Modules.Identity.Roles.Queries.GetRoles;
using POS.Application.Modules.Identity.Users.Commands.ResetUserPassword;
using POS.Application.Modules.Identity.Users.Commands.UpdateUser;
using POS.Application.Modules.Identity.Users.Commands.CreateUser;
using POS.Application.Modules.Identity.Users.Queries.GetUser;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Users;

public partial class UserEdit
{
    private UserFormModel? _model;
    private IReadOnlyList<RoleDto> _roles = [];
    private IReadOnlyList<BranchDto> _branches = [];
    private IReadOnlyList<string> _errors = [];
    private string _newPassword = string.Empty;
    private bool _notFound;
    private bool _saving;
    private bool _passwordResetDone;

    [Parameter]
    public Guid? Id { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IBranchesSyncService BranchesService { get; set; } = default!;

    private bool IsEdit => Id is not null;

    private string Title => L[IsEdit ? "Users.EditTitle" : "Users.New"];

    protected override async Task ParametersChangedAsync()
    {
        _roles = (await Sender.Send(new GetRolesQuery())).Value ?? [];
        _branches = await BranchesService.GetBranchesAsync();

        if (Id is null)
        {
            _model = new UserFormModel();
            return;
        }

        var user = await Sender.Send(new GetUserQuery(Id.Value));
        _notFound = !user.IsSuccess;
        _model = user.Value is null ? null : UserFormModel.From(user.Value);
    }

    private async Task SaveAsync()
    {
        if (_model is null || _saving)
        {
            return;
        }

        _saving = true;
        _passwordResetDone = false;
        try
        {
            var result = Id is { } id
                ? await Sender.Send(_model.ToUpdateCommand(id))
                : await Sender.Send(_model.ToCreateCommand());

            _errors = result.Errors;
            if (result.IsSuccess)
            {
                Toasts.Success(L["Common.Saved"]);
                Navigation.NavigateTo("users");
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task ResetPasswordAsync()
    {
        if (Id is not { } id)
        {
            return;
        }

        var result = await Sender.Send(new ResetUserPasswordCommand(id, _newPassword));
        _errors = result.Errors;
        _passwordResetDone = result.IsSuccess;
        if (result.IsSuccess)
        {
            _newPassword = string.Empty;
        }
    }
}
