# Module review

This is a repository and test-source review of the modules present in `src/POS.Web/Components/Pages`. It is not a claim that every screen was exercised in a browser. Existing automated coverage was inspected; this review ran the stock-count and dashboard-cancellation unit tests only (5 passed), and did not run the full suite or Playwright against a disposable database.

## Module coverage

| Area | Existing functionality found | Verification evidence | Remaining verification |
| --- | --- | --- | --- |
| Point of sale, invoices, returns | Catalog search, cart, payment modes, sale completion, invoice, return/void flows | `SalesCommandTests`, `SalesReturnTests`; POS and daily-flow Playwright scenarios exist | E2E not run in this review; validate on a throwaway database, including cashier permissions |
| Products and catalog | Product CRUD, lookups, image/import, barcode labels, export | `ProductCommandTests`, `ProductFieldsValidatorTests`, `ProductImportTests`, `LookupManagementTests`; feature E2E exists | Browser import/image/label workflow not run here |
| Inventory | Warehouses, movements, transfers, balances, physical counts | `StockCommandTests`; `StockCountTests` run 4/4 after this change; daily-flow E2E exists | Full browser flow and concurrent stock movement test not run here |
| Purchasing and suppliers | Orders, approval/receipt, supplier balances/payments, purchase returns | `PurchasingCommandTests`, `PurchaseReturnTests`; daily-flow E2E covers receive | Browser supplier payment and return flows not run here |
| Customers | CRUD, account payments/credit | `CustomerCommandTests` | Browser workflow not run here |
| Cash | Registers, shifts, cash movements and closing | `CashCommandTests`, `CashShiftTests`; daily-flow E2E covers opening a shift and expenses | Closing/review interactions not run here |
| Expenses | Expense records/categories and approvals | `ExpenseTests`, `ExpenseApprovalTests`; E2E source covers expense entry and approval setting | Browser review actions not run here |
| Reports/dashboard | Report queries and data calculations; dashboard and advisor pages use application queries | `ReportsTests` | No browser/data-range/export verification in this review |
| Users, roles, profile, sign-in | User and role workflows, password change, permission checks | `UserManagementTests`, `ChangeMyPasswordTests`, `RolePermissionSetTests`; auth and roles E2E specs exist | Browser suite not run here |
| Settings, audit, backup, printing | Settings/currency/logo, audit trail, backup settings, receipt/printer behavior | Settings, audit and printing test classes; printer/setup E2E specs exist | No live SQL Server backup or physical-printer test here |
| Public landing and account setup | Landing, sign-in, setup wizard, language entry points | Auth/setup E2E specs exist | No browser visual/responsive test here |

## Findings and fixes

- A posted inventory count displayed `counted quantity - opening snapshot`. Posting intentionally compares with the live stock balance to preserve sales and other movements made during a count, and the domain stores that actual adjustment as `PostedDifference`. The detail page now displays the posted delta. Regression coverage adds stock after a count starts, posts it, and asserts the resulting live-balance adjustment is `-5` while inventory ends at the counted quantity.
- Product import could be submitted again or have its input changed while a commit was in flight. The commit now checks that the preview is still eligible, the import form controls are disabled while busy, and busy state clears in a `finally` block.
- Dashboard initialization could continue using its component-owned `DbContext` after route navigation disposed the page scope. The production log sequence showed dashboard product/warehouse/stock-movement counts followed by EF enumeration against a disposed context; the later dashboard read also emitted the query warning for its two included collections before disposal. `ScopedComponentBase` now cancels its initialization settings read when the component is disposed, and Dashboard passes the same token to its settings and summary requests. An already-cancelled query test passes. This is a source/log diagnosis plus cancellation unit test, not a browser reproduction of the original timing.

## Known verification limits

- This repository has broad unit/integration and Playwright test sources, but passing results were not re-established for those suites in this review. Browser tests create and mutate business records; run them only on a disposable test database as the README warns.
- The UI uses shared primitives such as `Pager`, `SortableHeader`, `ActionMenu`, and `ExportMenu`, while individual modules compose their own tables and filters. Review visual consistency and every permission-specific empty/loading/error state in browser testing before production sign-off.
- Other pages still issue their own initialization and event-handler requests without a component-lifetime token. Long-running reads on those pages can therefore have the same scope-disposal race if a user navigates away mid-query. The fix is intentionally limited to the shared initial settings read and Dashboard's initialization requests; passing lifetime cancellation through every page action needs a wider review so mutating commands are not abandoned unintentionally.
- The POS mobile layout originally gave the outer page, product grid, and cart lines separate vertical overflow regions. The CSS now keeps vertical scrolling on the outer POS content region while the checkout action stays fixed at the bottom. This change was compiled, and the POS browser regression suite passed; a separate post-change mobile device screenshot check was not repeated.
- SQL Server-specific backup, deployment, and printer hardware behavior remain environment-dependent and are not validated by the SQLite unit tests.
