using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common.Abstractions;
using POS.Domain.Audit;
using POS.Domain.Branches;
using POS.Domain.Cash;
using POS.Domain.Catalog;
using POS.Domain.Customers;
using POS.Domain.Delivery;
using POS.Domain.Expenses;
using POS.Domain.Inventory;
using POS.Domain.Leads;
using POS.Domain.Purchasing;
using POS.Domain.Sales;
using POS.Domain.Settings;
using POS.Infrastructure.Identity;

namespace POS.Infrastructure.Persistence;

public class PosDbContext(DbContextOptions<PosDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductRecipeItem> ProductRecipeItems => Set<ProductRecipeItem>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Brand> Brands => Set<Brand>();

    public DbSet<Unit> Units => Set<Unit>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<StockBalance> StockBalances => Set<StockBalance>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public DbSet<StockCount> StockCounts => Set<StockCount>();

    public DbSet<Supplier> Suppliers => Set<Supplier>();

    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();

    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<CustomerLedgerEntry> CustomerLedgerEntries => Set<CustomerLedgerEntry>();

    public DbSet<CashRegister> CashRegisters => Set<CashRegister>();

    public DbSet<CashShift> CashShifts => Set<CashShift>();

    public DbSet<CashMovement> CashMovements => Set<CashMovement>();

    public DbSet<Sale> Sales => Set<Sale>();

    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    public DbSet<SalePayment> SalePayments => Set<SalePayment>();

    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();

    public DbSet<SaleVoidItem> SaleVoidItems => Set<SaleVoidItem>();

    public DbSet<PurchaseReturn> PurchaseReturns => Set<PurchaseReturn>();

    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();

    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<BusinessSettings> BusinessSettings => Set<BusinessSettings>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<KitchenPrinter> KitchenPrinters => Set<KitchenPrinter>();

    public DbSet<Kitchen> Kitchens => Set<Kitchen>();

    public DbSet<CategoryPrinterRoute> CategoryPrinterRoutes => Set<CategoryPrinterRoute>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<DeliveryZone> DeliveryZones => Set<DeliveryZone>();

    public DbSet<DeliveryDriver> DeliveryDrivers => Set<DeliveryDriver>();

    public DbSet<RestaurantTable> RestaurantTables => Set<RestaurantTable>();

    public DbSet<TableSection> TableSections => Set<TableSection>();

    public DbSet<TableOrder> TableOrders => Set<TableOrder>();

    public DbSet<TableOrderItem> TableOrderItems => Set<TableOrderItem>();

    public DbSet<DemoRequest> DemoRequests => Set<DemoRequest>();

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
    {
        // The stock ledger is append-only: a movement can be added but never edited or removed.
        if (ChangeTracker.Entries<StockMovement>().Any(e => e.State is EntityState.Modified or EntityState.Deleted))
        {
            throw new InvalidOperationException("Stock movements are immutable.");
        }

        try
        {
            await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException(exception);
        }
    }

    void IUnitOfWork.ClearTracking() => ChangeTracker.Clear();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PosDbContext).Assembly);
    }
}
