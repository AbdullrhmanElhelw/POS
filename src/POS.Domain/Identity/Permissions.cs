namespace POS.Domain.Identity;

/// <summary>Permission names. A role holds a set of these; handlers check them before acting.</summary>
public static class Permissions
{
    public const string ProductsView = "Products.View";
    public const string ProductsCreate = "Products.Create";
    public const string ProductsUpdate = "Products.Update";
    public const string ProductsDeactivate = "Products.Deactivate";
    public const string CatalogLookupsView = "Catalog.LookupsView";
    public const string CatalogLookupsManage = "Catalog.LookupsManage";
    public const string InventoryView = "Inventory.View";
    public const string InventoryAdjust = "Inventory.Adjust";
    public const string InventoryTransfer = "Inventory.Transfer";
    public const string InventoryManageWarehouses = "Inventory.ManageWarehouses";
    public const string InventoryCountsView = "Inventory.CountsView";
    public const string InventoryCountsManage = "Inventory.CountsManage";
    public const string PurchasesView = "Purchases.View";
    public const string PurchasesCreate = "Purchases.Create";
    public const string PurchasesApprove = "Purchases.Approve";
    public const string PurchasesReceive = "Purchases.Receive";
    public const string SuppliersManage = "Suppliers.Manage";
    public const string SuppliersPay = "Suppliers.Pay";
    public const string CustomersView = "Customers.View";
    public const string CustomersManage = "Customers.Manage";
    public const string CustomersCollect = "Customers.Collect";
    public const string CashView = "Cash.View";
    public const string CashManage = "Cash.Manage";
    public const string CashMove = "Cash.Move";
    public const string CashReview = "Cash.Review";
    public const string CashShiftOpen = "CashShift.Open";
    public const string CashShiftClose = "CashShift.Close";
    public const string SalesView = "Sales.View";
    public const string SalesCreate = "Sales.Create";
    public const string SalesApplyDiscount = "Sales.ApplyDiscount";
    public const string SalesCredit = "Sales.Credit";
    public const string TablesView = "Tables.View";
    public const string TablesManage = "Tables.Manage";
    public const string DeliveryDispatch = "Delivery.Dispatch";
    public const string DeliveryZonesView = "Delivery.ZonesView";
    public const string DeliveryZonesManage = "Delivery.ZonesManage";
    public const string DeliveryDriversView = "Delivery.DriversView";
    public const string DeliveryDriversManage = "Delivery.DriversManage";
    public const string ExpensesView = "Expenses.View";
    public const string ExpensesCreate = "Expenses.Create";
    public const string ExpensesApprove = "Expenses.Approve";
    public const string ExpensesManageCategories = "Expenses.ManageCategories";
    public const string ReportsView = "Reports.View";
    public const string AdvisorView = "Advisor.View";
    public const string SettingsManage = "Settings.Manage";
    public const string PrintersManage = "Printers.Manage";
    public const string BranchesManage = "Branches.Manage";
    public const string SystemServerConnection = "System.ServerConnection";
    public const string SystemBackup = "System.Backup";
    public const string AuditView = "Audit.View";
    public const string SalesReturn = "Sales.Return";
    public const string SalesCancel = "Sales.Cancel";
    public const string PurchasesReturn = "Purchases.Return";
    public const string UsersManage = "Users.Manage";

    public static readonly IReadOnlyList<string> All =
    [
        ProductsView,
        ProductsCreate,
        ProductsUpdate,
        ProductsDeactivate,
        CatalogLookupsView,
        CatalogLookupsManage,
        InventoryView,
        InventoryAdjust,
        InventoryTransfer,
        InventoryManageWarehouses,
        InventoryCountsView,
        InventoryCountsManage,
        PurchasesView,
        PurchasesCreate,
        PurchasesApprove,
        PurchasesReceive,
        SuppliersManage,
        SuppliersPay,
        CustomersView,
        CustomersManage,
        CustomersCollect,
        CashView,
        CashManage,
        CashMove,
        CashReview,
        CashShiftOpen,
        CashShiftClose,
        SalesView,
        SalesCreate,
        SalesApplyDiscount,
        SalesCredit,
        SalesReturn,
        SalesCancel,
        TablesView,
        TablesManage,
        DeliveryDispatch,
        DeliveryZonesView,
        DeliveryZonesManage,
        DeliveryDriversView,
        DeliveryDriversManage,
        ExpensesView,
        ExpensesCreate,
        ExpensesApprove,
        ExpensesManageCategories,
        ReportsView,
        AdvisorView,
        SettingsManage,
        PrintersManage,
        BranchesManage,
        SystemServerConnection,
        SystemBackup,
        AuditView,
        PurchasesReturn,
        UsersManage,
    ];
}
