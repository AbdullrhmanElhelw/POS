using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Paging;
using POS.Application.Modules.Purchasing;
using POS.Application.Modules.Purchasing.Orders.Queries.SearchPurchaseOrders;
using POS.Application.Modules.Purchasing.Suppliers.Queries.SearchSuppliers;
using POS.Domain.Purchasing;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Purchasing;

public sealed class PurchasingRepository(PosDbContext db) : IPurchasingRepository
{
    public Task<Supplier?> GetSupplierAsync(int id, CancellationToken cancellationToken) =>
        db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<SupplierDto?> GetSupplierDtoAsync(int id, CancellationToken cancellationToken) =>
        ToSupplierDto(SupplierRows().Where(s => s.Id == id)).FirstOrDefaultAsync(cancellationToken);

    public async Task<PagedResult<SupplierDto>> SearchSuppliersAsync(SearchSuppliersQuery query, CancellationToken cancellationToken)
    {
        var rows = SupplierRows();

        if (!query.IncludeInactive)
        {
            rows = rows.Where(s => s.IsActive);
        }

        if (query.OwedOnly)
        {
            rows = rows.Where(s => s.Payable > 0);
        }

        if (query.Term is not null)
        {
            rows = rows.Where(s => s.Name.Contains(query.Term) || (s.Phone != null && s.Phone.Contains(query.Term)));
        }

        var totalCount = await rows.CountAsync(cancellationToken);
        var items = await ToSupplierDto(rows
            .OrderBy(s => s.Name).ThenBy(s => s.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize))
            .ToListAsync(cancellationToken);

        return new PagedResult<SupplierDto>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task<decimal> GetPayableAsync(int supplierId, CancellationToken cancellationToken)
    {
        var received = await db.GoodsReceipts.Where(r => r.SupplierId == supplierId).SumAsync(r => (decimal?)r.Total, cancellationToken) ?? 0m;
        var paid = await db.SupplierPayments.Where(p => p.SupplierId == supplierId).SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;
        var returned = await db.PurchaseReturns.Where(r => r.SupplierId == supplierId).SumAsync(r => (decimal?)r.Total, cancellationToken) ?? 0m;
        return received - paid - returned;
    }

    public Task<PurchaseOrder?> GetOrderAsync(int id, CancellationToken cancellationToken) =>
        db.PurchaseOrders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<PurchaseOrderDto?> GetOrderDtoAsync(int id, CancellationToken cancellationToken)
    {
        var order = await ToOrderDto(OrderRows().Where(o => o.Id == id)).FirstOrDefaultAsync(cancellationToken);
        if (order is null)
        {
            return null;
        }

        var items = await (
            from i in db.PurchaseOrderItems.AsNoTracking()
            where EF.Property<int>(i, "PurchaseOrderId") == id
            join p in db.Products.AsNoTracking() on i.ProductId equals p.Id
            orderby i.Id
            select new PurchaseOrderItemDto(p.Id, p.Name, p.Sku, p.Unit!.Symbol, i.OrderedQuantity, i.ReceivedQuantity, i.UnitCost))
            .ToListAsync(cancellationToken);

        return order with { Items = items, Total = items.Sum(i => i.LineTotal) };
    }

    public async Task<PagedResult<PurchaseOrderDto>> SearchOrdersAsync(SearchPurchaseOrdersQuery query, CancellationToken cancellationToken)
    {
        var rows = OrderRows();

        if (query.Status is { } status)
        {
            rows = rows.Where(o => o.Status == status);
        }

        if (query.SupplierId is { } supplierId)
        {
            rows = rows.Where(o => o.SupplierId == supplierId);
        }

        if (query.Term is not null)
        {
            rows = rows.Where(o => o.Number.Contains(query.Term) || o.SupplierName.Contains(query.Term));
        }

        var totalCount = await rows.CountAsync(cancellationToken);
        var items = await ToOrderDto(rows
            .OrderByDescending(o => o.CreatedAtUtc).ThenByDescending(o => o.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize))
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseOrderDto>(items, totalCount, query.Page, query.PageSize);
    }

    public void AddSupplier(Supplier supplier) => db.Suppliers.Add(supplier);

    public void AddOrder(PurchaseOrder order) => db.PurchaseOrders.Add(order);

    public void AddReceipt(GoodsReceipt receipt) => db.GoodsReceipts.Add(receipt);

    public void AddPayment(SupplierPayment payment) => db.SupplierPayments.Add(payment);

    public void AddReturn(PurchaseReturn purchaseReturn) => db.PurchaseReturns.Add(purchaseReturn);

    public async Task<bool> IsSupplierInUseAsync(int supplierId, CancellationToken cancellationToken) =>
        await db.PurchaseOrders.AnyAsync(o => o.SupplierId == supplierId, cancellationToken)
        || await db.SupplierPayments.AnyAsync(p => p.SupplierId == supplierId, cancellationToken)
        || await db.PurchaseReturns.AnyAsync(r => r.SupplierId == supplierId, cancellationToken);

    public void RemoveSupplier(Supplier supplier) => db.Suppliers.Remove(supplier);

    private static IQueryable<SupplierDto> ToSupplierDto(IQueryable<SupplierRow> rows) =>
        rows.Select(s => new SupplierDto(s.Id, s.Name, s.Phone, s.Email, s.Address, s.TaxNumber, s.IsActive, s.Payable));

    private static IQueryable<PurchaseOrderDto> ToOrderDto(IQueryable<OrderRow> rows) =>
        rows.Select(o => new PurchaseOrderDto(
            o.Id, o.Number, o.SupplierId, o.SupplierName, o.WarehouseId, o.WarehouseName, o.Status, o.Total, o.CreatedAtUtc, o.Notes,
            Array.Empty<PurchaseOrderItemDto>()));

    private IQueryable<SupplierRow> SupplierRows() =>
        db.Suppliers.AsNoTracking().Select(s => new SupplierRow
        {
            Id = s.Id,
            Name = s.Name,
            Phone = s.Phone,
            Email = s.Email,
            Address = s.Address,
            TaxNumber = s.TaxNumber,
            IsActive = s.IsActive,
            Payable = (db.GoodsReceipts.Where(r => r.SupplierId == s.Id).Sum(r => (decimal?)r.Total) ?? 0m)
                - (db.SupplierPayments.Where(p => p.SupplierId == s.Id).Sum(p => (decimal?)p.Amount) ?? 0m)
                - (db.PurchaseReturns.Where(r => r.SupplierId == s.Id).Sum(r => (decimal?)r.Total) ?? 0m),
        });

    /// <summary>Order headers with the supplier and warehouse names; the total comes from the lines.</summary>
    private IQueryable<OrderRow> OrderRows() =>
        from o in db.PurchaseOrders.AsNoTracking()
        join s in db.Suppliers.AsNoTracking() on o.SupplierId equals s.Id
        join w in db.Warehouses.AsNoTracking() on o.WarehouseId equals w.Id
        select new OrderRow
        {
            Id = o.Id,
            Number = o.Number,
            SupplierId = s.Id,
            SupplierName = s.Name,
            WarehouseId = w.Id,
            WarehouseName = w.Name,
            Status = o.Status,
            Total = o.Items.Sum(i => (decimal?)(i.OrderedQuantity * i.UnitCost)) ?? 0m,
            CreatedAtUtc = o.CreatedAtUtc,
            Notes = o.Notes,
        };
}
