using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Identity.Roles;
using POS.Application.Modules.Identity.Roles.Commands.CreateRole;
using POS.Application.Modules.Identity.Roles.Commands.DeleteRole;
using POS.Application.Modules.Identity.Roles.Commands.SetRolePermissions;
using POS.Application.Modules.Identity.Roles.Queries.GetRoles;

namespace POS.Web.Components.Pages.Roles;

public partial class RoleList
{
    private readonly Dictionary<string, HashSet<string>> _granted = [];
    private readonly IReadOnlyList<PermissionGroup> _groups = PermissionGroups.Build();
    private IReadOnlyList<RoleDto>? _roles;
    private IReadOnlyList<string> _errors = [];
    private HashSet<string> _working = [];
    private string _selected = string.Empty;
    private string _newName = string.Empty;
    private bool _creating;
    private bool _saved;
    private bool _busy;
    private bool _confirmDelete;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync(null);

    private static bool IsBuiltIn(string role) =>
        role is POS.Domain.Identity.RoleNames.Admin or POS.Domain.Identity.RoleNames.Manager or POS.Domain.Identity.RoleNames.Cashier;

    private string RoleButtonClass(string name) =>
        "flex w-full items-center justify-between gap-2 rounded-xl px-3 py-2.5 text-sm font-medium transition " +
        (!_creating && name == _selected ? "bg-brand-50 text-brand-700" : "text-slate-700 hover:bg-slate-50");

    private bool IsGranted(string permission) => _working.Contains(permission);

    private bool AllGranted(PermissionGroup group) => group.Permissions.All(_working.Contains);

    private void Toggle(string permission, bool granted)
    {
        _saved = false;
        _ = granted ? _working.Add(permission) : _working.Remove(permission);
    }

    private void ToggleGroup(PermissionGroup group, bool granted)
    {
        foreach (var permission in group.Permissions)
        {
            Toggle(permission, granted);
        }
    }

    private void Select(string name)
    {
        _creating = false;
        _saved = false;
        _errors = [];
        _selected = name;
        _working = [.. _granted[name]];
    }

    private void StartNew()
    {
        _creating = true;
        _saved = false;
        _errors = [];
        _newName = string.Empty;
        _working = [];
    }

    private async Task LoadAsync(string? select)
    {
        var result = await Sender.Send(new GetRolesQuery());
        _errors = result.Errors;
        _roles = result.Value ?? [];
        _granted.Clear();
        foreach (var role in _roles)
        {
            _granted[role.Name] = [.. role.Permissions];
        }

        var target = select ?? (_roles.Any(r => r.Name == _selected) ? _selected : _roles.FirstOrDefault()?.Name);
        if (target is not null)
        {
            Select(target);
        }
    }

    private async Task SaveAsync()
    {
        _busy = true;
        var name = _creating ? _newName.Trim() : _selected;
        var result = _creating
            ? await Sender.Send(new CreateRoleCommand(name, _working))
            : await Sender.Send(new SetRolePermissionsCommand(name, _working));
        _busy = false;
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            await LoadAsync(name);
            _saved = true;
        }
    }

    private async Task DeleteAsync()
    {
        _confirmDelete = false;
        var result = await Sender.Send(new DeleteRoleCommand(_selected));
        _errors = result.Errors;
        if (result.IsSuccess)
        {
            _selected = string.Empty;
            await LoadAsync(null);
        }
    }
}
