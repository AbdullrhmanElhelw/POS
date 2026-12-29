using System.ComponentModel.DataAnnotations;
using POS.Application.Modules.Identity.Users;
using POS.Application.Modules.Identity.Users.Commands.CreateUser;
using POS.Application.Modules.Identity.Users.Commands.UpdateUser;

namespace POS.Web.Models;

public sealed class UserFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string UserName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Validation.Required")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Validation.Required")]
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string Password { get; set; } = string.Empty;
    public int? BranchId { get; set; }

    public static UserFormModel From(UserDto user) => new()
    {
        UserName = user.UserName,
        FullName = user.FullName,
        RoleName = user.RoleName ?? string.Empty,
        IsActive = user.IsActive,
        BranchId = user.BranchId,
    };

    public CreateUserCommand ToCreateCommand() => new()
    {
        UserName = UserName,
        FullName = FullName,
        RoleName = RoleName,
        Password = Password,
        BranchId = BranchId,
    };

    public UpdateUserCommand ToUpdateCommand(Guid id) => new()
    {
        Id = id,
        UserName = UserName,
        FullName = FullName,
        RoleName = RoleName,
        IsActive = IsActive,
        BranchId = BranchId,
    };
}
