using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.UpdateSupplier;

public sealed record UpdateSupplierCommand : ICommand, ISupplierFields, IRequirePermission
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? TaxNumber { get; init; }

    string IRequirePermission.Permission => Permissions.SuppliersManage;
}
