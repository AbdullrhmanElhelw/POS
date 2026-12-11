using System.ComponentModel.DataAnnotations;

namespace POS.Web.Models;

public sealed class ChangePasswordFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation.Required")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation.Required")]
    [Compare(nameof(NewPassword), ErrorMessage = "Profile.Password.Mismatch")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
