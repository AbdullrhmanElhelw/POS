using System.ComponentModel.DataAnnotations;
using POS.Application.Modules.Cash;
using POS.Application.Modules.Cash.Registers.Commands.CreateRegister;
using POS.Application.Modules.Cash.Registers.Commands.UpdateRegister;

namespace POS.Web.Models;

public sealed class RegisterFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string Name { get; set; } = string.Empty;

    public static RegisterFormModel From(CashRegisterDto register) => new() { Name = register.Name };

    public CreateRegisterCommand ToCreateCommand() => new() { Name = Name };

    public UpdateRegisterCommand ToUpdateCommand(int id) => new() { Id = id, Name = Name };
}
