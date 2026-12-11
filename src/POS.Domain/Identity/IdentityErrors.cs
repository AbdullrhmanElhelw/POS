namespace POS.Domain.Identity;

/// <summary>Culture-neutral error codes for user and role management; each has a localized message in the UI.</summary>
public static class IdentityErrors
{
    public const string UserNameRequired = "User.UserName.Required";
    public const string UserNameTooLong = "User.UserName.TooLong";
    public const string UserNameInvalid = "User.UserName.Invalid";
    public const string UserNameDuplicate = "User.UserName.Duplicate";
    public const string FullNameRequired = "User.FullName.Required";
    public const string FullNameTooLong = "User.FullName.TooLong";
    public const string PasswordRequired = "User.Password.Required";
    public const string PasswordWeak = "User.Password.Weak";
    public const string CurrentPasswordRequired = "User.CurrentPassword.Required";
    public const string CurrentPasswordWrong = "User.CurrentPassword.Wrong";
    public const string RoleRequired = "User.Role.Required";
    public const string RoleNotFound = "User.Role.NotFound";
    public const string UserNotFound = "User.NotFound";
    public const string CannotDeactivateSelf = "User.CannotDeactivateSelf";
    public const string CannotDemoteSelf = "User.CannotDemoteSelf";
    public const string PermissionInvalid = "Role.Permission.Invalid";
    public const string RoleNameRequired = "Role.Name.Required";
    public const string RoleNameTooLong = "Role.Name.TooLong";
    public const string RoleNameDuplicate = "Role.Name.Duplicate";
    public const string RoleInUse = "Role.InUse";
    public const string RoleBuiltIn = "Role.BuiltIn";
    public const string AdminMustManageUsers = "Role.AdminMustManageUsers";
}
