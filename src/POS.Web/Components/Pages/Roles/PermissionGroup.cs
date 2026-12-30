namespace POS.Web.Components.Pages.Roles;

public sealed record PermissionGroup(string Module, IReadOnlyList<string> Permissions);
