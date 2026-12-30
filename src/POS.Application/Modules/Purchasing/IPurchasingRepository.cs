using POS.Application.Common.Paging;
using POS.Application.Modules.Purchasing.Orders.Queries.SearchPurchaseOrders;
using POS.Application.Modules.Purchasing.Suppliers.Queries.SearchSuppliers;
using POS.Domain.Purchasing;

namespace POS.Application.Modules.Purchasing;

/// <summary>Persistence contract owned by the Purchasing module and implemented by Infrastructure.</summary>
public interface IPurchasingRepository
{
    Task<Supplier?> GetSupplierAsync(int id, CancellationToken cancellationToken);

    Task<SupplierDto?> GetSupplierDtoAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<SupplierDto>> SearchSuppliersAsync(SearchSuppliersQuery query, CancellationToken cancellationToken);

    /// <summary>Received goods minus payments and returns for one supplier.</summary>
    Task<decimal> GetPayableAsync(int supplierId, CancellationToken cancellationToken);

    Task<PurchaseOrder?> GetOrderAsync(int id, CancellationToken cancellationToken);

    Task<PurchaseOrderDto?> GetOrderDtoAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<PurchaseOrderDto>> SearchOrdersAsync(SearchPurchaseOrdersQuery query, CancellationToken cancellationToken);

    void AddSupplier(Supplier supplier);

    void AddOrder(PurchaseOrder order);

    void AddReceipt(GoodsReceipt receipt);

    void AddPayment(SupplierPayment payment);

    void AddReturn(PurchaseReturn purchaseReturn);

    Task<bool> IsSupplierInUseAsync(int supplierId, CancellationToken cancellationToken);

    void RemoveSupplier(Supplier supplier);
}
