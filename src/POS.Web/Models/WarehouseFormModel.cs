using System.ComponentModel.DataAnnotations;
using POS.Application.Modules.Inventory.Warehouses;
using POS.Application.Modules.Inventory.Warehouses.Commands.CreateWarehouse;
using POS.Application.Modules.Inventory.Warehouses.Commands.UpdateWarehouse;

namespace POS.Web.Models;

public sealed class WarehouseFormModel
{
    [Required(ErrorMessage = "Validation.Required")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Validation.Required")]
    public string Code { get; set; } = string.Empty;

    public static WarehouseFormModel From(WarehouseDto warehouse) => new() { Name = warehouse.Name, Code = warehouse.Code };

    public CreateWarehouseCommand ToCreateCommand() => new() { Name = Name, Code = Code };

    public UpdateWarehouseCommand ToUpdateCommand(int id) => new() { Id = id, Name = Name, Code = Code };
}
