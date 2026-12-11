namespace POS.Application.Modules.Identity.Roles;

public sealed record RoleDto(string Name, IReadOnlyList<string> Permissions);
