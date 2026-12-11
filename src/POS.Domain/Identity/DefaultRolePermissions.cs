namespace POS.Domain.Identity;

public static class DefaultRolePermissions
{
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Map { get; } =
        new Dictionary<string, IReadOnlyList<string>>
        {
            [RoleNames.Admin] = Permissions.All,
            [RoleNames.Manager] =
            [
                Permissions.ProductsView,
                Permissions.ProductsCreate,
                Permissions.ProductsUpdate,
                Permissions.ProductsDeactivate,
                Permissions.InventoryView,
                Permissions.InventoryAdjust,
                Permissions.InventoryTransfer,
                Permissions.InventoryManageWarehouses,
                Permissions.PurchasesView,
                Permissions.PurchasesCreate,
                Permissions.PurchasesApprove,
                Permissions.PurchasesReceive,
                Permissions.SuppliersManage,
                Permissions.SuppliersPay,
                Permissions.CustomersView,
                Permissions.CustomersManage,
                Permissions.CustomersCollect,
                Permissions.CashView,
                Permissions.CashManage,
                Permissions.CashMove,
                Permissions.CashReview,
                Permissions.CashShiftOpen,
                Permissions.CashShiftClose,
                Permissions.SalesView,
                Permissions.SalesCreate,
                Permissions.SalesApplyDiscount,
                Permissions.SalesCredit,
                Permissions.ExpensesView,
                Permissions.ExpensesCreate,
                Permissions.ExpensesApprove,
                Permissions.ExpensesManageCategories,
                Permissions.ReportsView,
                Permissions.SalesReturn,
                Permissions.SalesCancel,
                Permissions.PurchasesReturn,
            ],
            [RoleNames.Cashier] = [Permissions.ProductsView, Permissions.CustomersView, Permissions.CashView, Permissions.CashShiftOpen, Permissions.CashShiftClose, Permissions.SalesView, Permissions.SalesCreate],
        };
}
