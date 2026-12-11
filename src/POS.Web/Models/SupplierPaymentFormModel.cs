using POS.Application.Modules.Purchasing.Suppliers.Commands.RecordSupplierPayment;

namespace POS.Web.Models;

public sealed class SupplierPaymentFormModel
{
    public decimal Amount { get; set; }
    public string? Method { get; set; }
    public string? Reference { get; set; }
    public string? Note { get; set; }

    public RecordSupplierPaymentCommand ToCommand(int supplierId) => new()
    {
        SupplierId = supplierId, Amount = Amount, Method = Method, Reference = Reference, Note = Note,
    };
}
