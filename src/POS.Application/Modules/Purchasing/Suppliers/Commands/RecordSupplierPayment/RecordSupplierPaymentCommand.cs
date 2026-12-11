using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Purchasing.Suppliers.Commands.RecordSupplierPayment;

public sealed record RecordSupplierPaymentCommand : ICommand, IRequirePermission
{
    public int SupplierId { get; init; }
    public decimal Amount { get; init; }
    public string? Method { get; init; }
    public string? Reference { get; init; }
    public string? Note { get; init; }

    string IRequirePermission.Permission => Permissions.SuppliersPay;
}
