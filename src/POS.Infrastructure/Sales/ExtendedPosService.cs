using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Restaurant;
using POS.Domain.Cash;
using POS.Domain.Common;
using POS.Domain.Delivery;
using POS.Domain.Sales;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Sales;

public sealed class ExtendedPosService(PosDbContext db) : IExtendedPosService
{
    public async Task<IReadOnlyList<DeliveryZoneDto>> GetZonesAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = db.DeliveryZones.AsNoTracking();
        if (activeOnly) query = query.Where(z => z.IsActive);
        return await query.OrderBy(z => z.Name)
            .Select(z => new DeliveryZoneDto(z.Id, z.Name, z.Fee, z.IsActive))
            .ToListAsync(ct);
    }

    public async Task SaveZoneAsync(int? id, string name, decimal fee, bool isActive, CancellationToken ct = default)
    {
        if (id is { } zoneId)
        {
            var zone = await db.DeliveryZones.FirstOrDefaultAsync(z => z.Id == zoneId, ct)
                ?? throw new DomainException("Delivery.ZoneNotFound");
            zone.Update(name, fee, isActive);
        }
        else
        {
            db.DeliveryZones.Add(DeliveryZone.Create(name, fee));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<DeliveryDriverDto>> GetDriversAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = db.DeliveryDrivers.AsNoTracking();
        if (activeOnly) query = query.Where(d => d.IsActive);
        return await query.OrderBy(d => d.Name)
            .Select(d => new DeliveryDriverDto(d.Id, d.Name, d.Phone, d.IsActive))
            .ToListAsync(ct);
    }

    public async Task SaveDriverAsync(int? id, string name, string? phone, bool isActive, CancellationToken ct = default)
    {
        if (id is { } driverId)
        {
            var driver = await db.DeliveryDrivers.FirstOrDefaultAsync(d => d.Id == driverId, ct)
                ?? throw new DomainException("Delivery.DriverNotFound");
            driver.Update(name, phone, isActive);
        }
        else
        {
            db.DeliveryDrivers.Add(DeliveryDriver.Create(name, phone));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<TableSectionDto>> GetSectionsAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = db.TableSections.AsNoTracking();
        if (activeOnly) query = query.Where(s => s.IsActive);
        var sections = await query.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Name).ToListAsync(ct);

        var tables = await db.RestaurantTables.AsNoTracking().ToListAsync(ct);
        var openTableIds = (await db.TableOrders.AsNoTracking()
            .Where(o => o.Status == TableOrderStatus.Open)
            .Select(o => o.TableId)
            .ToListAsync(ct)).ToHashSet();

        return sections.Select(s =>
        {
            var sectionTables = tables.Where(t => t.SectionId == s.Id).ToList();
            var occupied = sectionTables.Count(t => openTableIds.Contains(t.Id));
            return new TableSectionDto(s.Id, s.Name, s.DisplayOrder, s.IsActive, sectionTables.Count, occupied);
        }).ToList();
    }

    public async Task SaveSectionAsync(int? id, string name, int displayOrder, bool isActive, CancellationToken ct = default)
    {
        if (id is { } sectionId)
        {
            var section = await db.TableSections.FirstOrDefaultAsync(s => s.Id == sectionId, ct)
                ?? throw new DomainException("Tables.SectionNotFound");
            section.Update(name, displayOrder, isActive);
        }
        else
        {
            db.TableSections.Add(TableSection.Create(name, displayOrder));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<RestaurantTableDto>> GetTablesAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var query = db.RestaurantTables.AsNoTracking();
        if (activeOnly) query = query.Where(t => t.IsActive);
        var tables = await query.OrderBy(t => t.Code).ThenBy(t => t.Name).ToListAsync(ct);
        var sections = await db.TableSections.AsNoTracking().ToDictionaryAsync(s => s.Id, s => s.Name, ct);

        var openOrders = await db.TableOrders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.Status == TableOrderStatus.Open)
            .ToListAsync(ct);

        var orderByTable = openOrders.ToDictionary(o => o.TableId);
        return tables.Select(t =>
        {
            var sectionName = t.SectionId is { } sid && sections.TryGetValue(sid, out var sn) ? sn : null;
            if (orderByTable.TryGetValue(t.Id, out var order))
            {
                var total = order.Items.Sum(i => Math.Max(0m, i.Quantity * i.UnitPrice - i.LineDiscount));
                return new RestaurantTableDto(t.Id, t.Name, t.Code, t.Capacity, t.IsActive, order.Id, order.Items.Count, total, t.SectionId, sectionName);
            }

            return new RestaurantTableDto(t.Id, t.Name, t.Code, t.Capacity, t.IsActive, null, 0, 0m, t.SectionId, sectionName);
        }).ToList();
    }

    public async Task SaveTableAsync(int? id, string name, string code, int capacity, bool isActive, int? sectionId = null, CancellationToken ct = default)
    {
        if (id is { } tableId)
        {
            var table = await db.RestaurantTables.FirstOrDefaultAsync(t => t.Id == tableId, ct)
                ?? throw new DomainException("Tables.NotFound");
            table.Update(name, code, capacity, isActive, sectionId);
        }
        else
        {
            db.RestaurantTables.Add(RestaurantTable.Create(name, code, capacity, sectionId));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task CreateBulkTablesAsync(int sectionId, int count, string prefix, int capacity, CancellationToken ct = default)
    {
        var section = await db.TableSections.AsNoTracking().FirstOrDefaultAsync(s => s.Id == sectionId, ct)
            ?? throw new DomainException("Tables.SectionNotFound");

        var clampedCount = Math.Clamp(count, 1, 50);
        var cleanPrefix = string.IsNullOrWhiteSpace(prefix) ? $"S{sectionId}-T" : prefix.Trim();
        var existingCodes = (await db.RestaurantTables.AsNoTracking().Select(t => t.Code).ToListAsync(ct))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var nextIndex = 1;
        for (var i = 0; i < clampedCount; i++)
        {
            string code;
            do
            {
                code = $"{cleanPrefix}{nextIndex}";
                nextIndex++;
            } while (existingCodes.Contains(code));

            existingCodes.Add(code);
            var tableName = $"{section.Name} - {nextIndex - 1}";
            db.RestaurantTables.Add(RestaurantTable.Create(tableName, code, capacity, sectionId));
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<TableOrderDto?> GetOpenTableOrderAsync(int tableId, CancellationToken ct = default)
    {
        var order = await db.TableOrders.AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.TableId == tableId && o.Status == TableOrderStatus.Open, ct);
        return order is null ? null : MapTableOrder(order, await GetTableSectionNameAsync(order.TableId, ct));
    }

    public async Task<TableOrderDto?> GetTableOrderByIdAsync(int orderId, CancellationToken ct = default)
    {
        var order = await db.TableOrders.AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);
        return order is null ? null : MapTableOrder(order, await GetTableSectionNameAsync(order.TableId, ct));
    }

    private async Task<string?> GetTableSectionNameAsync(int tableId, CancellationToken ct)
    {
        return await (
            from t in db.RestaurantTables.AsNoTracking()
            join s in db.TableSections.AsNoTracking() on t.SectionId equals s.Id
            where t.Id == tableId
            select s.Name).FirstOrDefaultAsync(ct);
    }

    public async Task<int> SaveAndPrintKitchenOrderAsync(
        int tableId, int shiftId, Guid cashierUserId, string cashierName, int warehouseId, int? customerId,
        IReadOnlyList<TableOrderItemInput> items, CancellationToken ct = default)
    {
        if (items.Count == 0)
        {
            throw new DomainException(SalesErrors.LinesRequired);
        }

        var table = await db.RestaurantTables.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tableId, ct)
            ?? throw new DomainException("Tables.NotFound");

        var existing = await db.TableOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.TableId == tableId && o.Status == TableOrderStatus.Open, ct);

        var prevPrintedByKey = existing?.Items
            .GroupBy(x => (x.ProductId, Note: x.Note ?? string.Empty))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.PrintedQuantity))
            ?? new Dictionary<(int ProductId, string Note), decimal>();

        var mappedItems = items.Select(i =>
        {
            var key = (i.ProductId, Note: i.Note?.Trim() ?? string.Empty);
            var prevPrinted = prevPrintedByKey.GetValueOrDefault(key);
            var delta = Math.Max(0m, i.Quantity - prevPrinted);
            return TableOrderItem.Create(
                i.ProductId, i.ProductName, i.Sku, i.Quantity, i.UnitPrice, i.LineDiscount, i.TaxRatePercent, i.DiscountAllowed,
                i.Note, printedQuantity: i.Quantity, lastDeltaQuantity: delta);
        }).ToList();

        if (existing is null)
        {
            var nextTicket = (await db.TableOrders.AsNoTracking().MaxAsync(o => (int?)o.KitchenTicketNumber, ct) ?? 0) + 1;
            existing = TableOrder.Open(table.Id, table.Name, shiftId, cashierUserId, cashierName, warehouseId, customerId, nextTicket);
            existing.ReplaceItems(mappedItems, customerId, warehouseId);
            existing.MarkKitchenPrinted();
            db.TableOrders.Add(existing);
        }
        else
        {
            existing.ReplaceItems(mappedItems, customerId, warehouseId);
            existing.MarkKitchenPrinted();
        }

        await db.SaveChangesAsync(ct);
        return existing.Id;
    }

    public async Task CloseTableOrderAsync(int tableOrderId, int saleId, CancellationToken ct = default)
    {
        var order = await db.TableOrders.FirstOrDefaultAsync(o => o.Id == tableOrderId, ct);
        if (order is not null && order.Status == TableOrderStatus.Open)
        {
            order.Close(saleId);
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<DispatchOrderDto>> GetDeliveryOrdersAsync(DateOnly? date, bool pendingOnly, CancellationToken ct = default)
    {
        var query = from s in db.Sales.AsNoTracking()
                    where s.OrderType == OrderType.Delivery && s.VoidedAtUtc == null
                    join c in db.Customers.AsNoTracking() on s.CustomerId equals c.Id into customers
                    from c in customers.DefaultIfEmpty()
                    select new { Sale = s, CustomerName = c == null ? null : c.Name, CustomerPhone = c == null ? null : c.Phone };

        if (pendingOnly)
        {
            query = query.Where(x => x.Sale.DriverId == null);
        }

        if (date is { } d)
        {
            var (startUtc, endUtc) = ToUtcDayRange(d, d);
            query = query.Where(x => x.Sale.CreatedAtUtc >= startUtc && x.Sale.CreatedAtUtc < endUtc);
        }

        var rows = await query.OrderByDescending(x => x.Sale.CreatedAtUtc).Take(200).ToListAsync(ct);
        var cashBySale = await db.SalePayments.AsNoTracking()
            .Where(p => p.Method == PaymentMethod.Cash && rows.Select(r => r.Sale.Id).Contains(EF.Property<int>(p, "SaleId")))
            .GroupBy(p => EF.Property<int>(p, "SaleId"))
            .Select(g => new { SaleId = g.Key, Cash = g.Sum(p => p.Amount) })
            .ToDictionaryAsync(x => x.SaleId, x => x.Cash, ct);

        return rows.Select(r => new DispatchOrderDto(
            r.Sale.Id,
            r.Sale.ReceiptSequence,
            r.Sale.Number,
            r.Sale.CreatedAtUtc,
            r.CustomerName,
            r.CustomerPhone,
            r.Sale.DeliveryAddress,
            r.Sale.DeliveryZoneName,
            r.Sale.DeliveryFee,
            r.Sale.Total,
            cashBySale.GetValueOrDefault(r.Sale.Id, 0m),
            r.Sale.DriverId,
            r.Sale.DriverName,
            r.Sale.DispatchedAtUtc)).ToList();
    }

    public async Task<DispatchManifestDto> AssignDriverAsync(int driverId, IReadOnlyCollection<int> saleIds, CancellationToken ct = default)
    {
        var driver = await db.DeliveryDrivers.AsNoTracking().FirstOrDefaultAsync(d => d.Id == driverId, ct)
            ?? throw new DomainException("Delivery.DriverNotFound");

        var sales = await db.Sales.Where(s => saleIds.Contains(s.Id) && s.OrderType == OrderType.Delivery).ToListAsync(ct);
        foreach (var sale in sales)
        {
            sale.AssignDriver(driver.Id, driver.Name);
        }

        await db.SaveChangesAsync(ct);

        var allOrders = await GetDeliveryOrdersAsync(null, false, ct);
        var assigned = allOrders.Where(o => saleIds.Contains(o.SaleId)).ToList();

        return new DispatchManifestDto(
            driver.Name,
            driver.Phone,
            DateTime.UtcNow,
            assigned,
            assigned.Sum(o => o.Total),
            assigned.Sum(o => o.DeliveryFee),
            assigned.Sum(o => o.CashAmount));
    }

    public async Task<ShiftReportDto?> GetShiftReportAsync(int shiftId, CancellationToken ct = default)
    {
        var shift = await db.CashShifts.AsNoTracking()
            .Include(s => s.Movements)
            .FirstOrDefaultAsync(s => s.Id == shiftId, ct);
        if (shift is null) return null;

        var register = await db.CashRegisters.AsNoTracking().FirstOrDefaultAsync(r => r.Id == shift.RegisterId, ct);
        var sales = await db.Sales.AsNoTracking()
            .Include(s => s.Payments)
            .Include(s => s.Returns)
            .Where(s => s.ShiftId == shiftId && s.VoidedAtUtc == null)
            .ToListAsync(ct);

        var gross = sales.Sum(s => s.Total);
        var returns = sales.Sum(s => s.Returns.Sum(r => r.Total));
        var cashSales = sales.Sum(s => s.Payments.Where(p => p.Method == PaymentMethod.Cash).Sum(p => p.Amount));
        var cardSales = sales.Sum(s => s.Payments.Where(p => p.Method == PaymentMethod.Card).Sum(p => p.Amount));
        var creditSales = sales.Sum(s => s.Payments.Where(p => p.Method == PaymentMethod.Credit).Sum(p => p.Amount));
        var deliveryFees = sales.Sum(s => s.DeliveryFee);
        var cashIn = shift.Movements.Where(m => m.Type == CashMovementType.Deposit).Sum(m => m.Amount);
        var cashOut = shift.Movements.Where(m => m.Type is CashMovementType.Withdrawal or CashMovementType.Expense).Sum(m => Math.Abs(m.Amount));

        return new ShiftReportDto(
            shift.Id,
            register?.Name ?? $"#{shift.RegisterId}",
            shift.CashierName,
            shift.CreatedAtUtc,
            shift.ClosedAtUtc,
            shift.OpeningAmount,
            shift.ExpectedAmount,
            shift.CountedAmount,
            shift.CountedAmount is { } counted ? counted - shift.ExpectedAmount : null,
            sales.Count,
            gross,
            returns,
            gross - returns,
            cashSales,
            cardSales,
            creditSales,
            deliveryFees,
            cashIn,
            cashOut);
    }

    public async Task<IReadOnlyList<CashierUserOptionDto>> GetCashierUsersAsync(CancellationToken ct = default) =>
        await db.Users.AsNoTracking()
            .OrderBy(u => u.FullName)
            .Select(u => new CashierUserOptionDto(u.Id, u.UserName ?? string.Empty, u.FullName))
            .ToListAsync(ct);

    public async Task<FilteredSalesReportDto> GetFilteredSalesReportAsync(DateOnly from, DateOnly to, Guid? userId, CancellationToken ct = default)
    {
        var (startUtc, endUtc) = ToUtcDayRange(from, to);
        var query = db.Sales.AsNoTracking()
            .Include(s => s.Payments)
            .Include(s => s.Returns)
            .Where(s => s.VoidedAtUtc == null && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc);

        if (userId is { } uid)
        {
            query = query.Where(s => s.CashierUserId == uid);
        }

        var sales = await query.ToListAsync(ct);
        var gross = sales.Sum(s => s.Total);
        var returns = sales.Sum(s => s.Returns.Sum(r => r.Total));
        var cash = sales.Sum(s => s.Payments.Where(p => p.Method == PaymentMethod.Cash).Sum(p => p.Amount));
        var card = sales.Sum(s => s.Payments.Where(p => p.Method == PaymentMethod.Card).Sum(p => p.Amount));
        var credit = sales.Sum(s => s.Payments.Where(p => p.Method == PaymentMethod.Credit).Sum(p => p.Amount));
        var delivery = sales.Sum(s => s.DeliveryFee);

        var byCashier = sales.GroupBy(s => s.CashierName)
            .Select(g => new CashierSalesBreakdownDto(g.Key, g.Count(), g.Sum(s => s.Total - s.Returns.Sum(r => r.Total))))
            .OrderByDescending(x => x.NetSales)
            .ToList();

        var byType = sales.GroupBy(s => s.OrderType)
            .Select(g => new OrderTypeBreakdownDto(g.Key, g.Count(), g.Sum(s => s.Total - s.Returns.Sum(r => r.Total))))
            .OrderByDescending(x => x.NetSales)
            .ToList();

        return new FilteredSalesReportDto(sales.Count, gross, returns, gross - returns, cash, card, credit, delivery, byCashier, byType);
    }

    public async Task<PurchasesReportDto> GetPurchasesReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var (startUtc, endUtc) = ToUtcDayRange(from, to);
        var orders = await db.PurchaseOrders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.CreatedAtUtc >= startUtc && o.CreatedAtUtc < endUtc)
            .ToListAsync(ct);
        var returns = await db.PurchaseReturns.AsNoTracking()
            .Include(r => r.Items)
            .Where(r => r.CreatedAtUtc >= startUtc && r.CreatedAtUtc < endUtc)
            .ToListAsync(ct);

        return new PurchasesReportDto(
            orders.Count,
            orders.Sum(o => o.Items.Sum(i => i.OrderedQuantity * i.UnitCost)),
            returns.Count,
            returns.Sum(r => r.Items.Sum(i => i.Quantity * i.UnitCost)));
    }

    public async Task<IReadOnlyList<CustomerReportRowDto>> GetCustomersReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var (startUtc, endUtc) = ToUtcDayRange(from, to);
        var rows = await (
            from s in db.Sales.AsNoTracking()
            where s.VoidedAtUtc == null && s.CustomerId != null && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc
            join c in db.Customers.AsNoTracking() on s.CustomerId equals c.Id
            select new
            {
                c.Id,
                c.Name,
                c.Phone,
                s.Total,
                Credit = s.Payments.Where(p => p.Method == PaymentMethod.Credit).Sum(p => (decimal?)p.Amount) ?? 0m,
            }).ToListAsync(ct);

        return rows.GroupBy(x => new { x.Id, x.Name, x.Phone })
            .Select(g => new CustomerReportRowDto(g.Key.Id, g.Key.Name, g.Key.Phone, g.Count(), g.Sum(x => x.Total), g.Sum(x => x.Credit)))
            .OrderByDescending(x => x.TotalSpent)
            .ToList();
    }

    public async Task<IReadOnlyList<ShiftReportRowDto>> GetShiftsReportAsync(DateOnly from, DateOnly to, Guid? userId, CancellationToken ct = default)
    {
        var (startUtc, endUtc) = ToUtcDayRange(from, to);
        var query = from s in db.CashShifts.AsNoTracking().Include(s => s.Movements)
                    join r in db.CashRegisters.AsNoTracking() on s.RegisterId equals r.Id
                    where s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc
                    select new { Shift = s, RegisterName = r.Name };

        if (userId is { } uid)
        {
            query = query.Where(x => x.Shift.CashierUserId == uid);
        }

        var rows = await query.OrderByDescending(x => x.Shift.CreatedAtUtc).ToListAsync(ct);
        return rows.Select(x => new ShiftReportRowDto(
            x.Shift.Id,
            x.RegisterName,
            x.Shift.CashierName,
            x.Shift.CreatedAtUtc,
            x.Shift.ClosedAtUtc,
            x.Shift.OpeningAmount,
            x.Shift.ExpectedAmount,
            x.Shift.CountedAmount,
            x.Shift.CountedAmount is { } counted ? counted - x.Shift.ExpectedAmount : null)).ToList();
    }

    public async Task<IReadOnlyList<DeliveryZoneReportRowDto>> GetDeliveryZonesReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var (startUtc, endUtc) = ToUtcDayRange(from, to);
        var sales = await db.Sales.AsNoTracking()
            .Where(s => s.VoidedAtUtc == null && s.OrderType == OrderType.Delivery && s.CreatedAtUtc >= startUtc && s.CreatedAtUtc < endUtc)
            .Select(s => new { s.DeliveryZoneName, s.DeliveryFee, s.Total })
            .ToListAsync(ct);

        return sales.GroupBy(s => string.IsNullOrWhiteSpace(s.DeliveryZoneName) ? "-" : s.DeliveryZoneName!)
            .Select(g => new DeliveryZoneReportRowDto(g.Key, g.Count(), g.Sum(x => x.DeliveryFee), g.Sum(x => x.Total)))
            .OrderByDescending(x => x.SalesTotal)
            .ToList();
    }

    private static (DateTime StartUtc, DateTime EndUtc) ToUtcDayRange(DateOnly from, DateOnly to)
    {
        var startLocal = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local);
        var endLocal = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local);
        return (startLocal.ToUniversalTime(), endLocal.ToUniversalTime());
    }

    private static TableOrderDto MapTableOrder(TableOrder order, string? sectionName = null) => new(
        order.Id,
        order.TableId,
        order.TableName,
        order.ShiftId,
        order.CashierName,
        order.CustomerId,
        order.WarehouseId,
        order.KitchenTicketNumber,
        order.CreatedAtUtc,
        order.KitchenPrintedAtUtc,
        order.Items.Select(i => new TableOrderItemInput(
            i.ProductId, i.ProductName, i.Sku, i.Quantity, i.UnitPrice, i.LineDiscount, i.TaxRatePercent, i.DiscountAllowed,
            i.Note, i.PrintedQuantity, i.LastDeltaQuantity)).ToList(),
        sectionName);
}
