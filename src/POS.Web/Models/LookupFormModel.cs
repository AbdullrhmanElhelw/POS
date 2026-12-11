using System.ComponentModel.DataAnnotations;

namespace POS.Web.Models;

public sealed class LookupFormModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Validation.Required")]
    public string Name { get; set; } = string.Empty;

    public int? ParentId { get; set; }

    public string Symbol { get; set; } = string.Empty;
}
