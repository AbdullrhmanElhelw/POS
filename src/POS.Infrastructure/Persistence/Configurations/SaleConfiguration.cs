using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Cash;
using POS.Domain.Customers;
using POS.Domain.Inventory;
using POS.Domain.Sales;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");
        builder.Property(s => s.Number).HasMaxLength(Sale.NumberMaxLength).IsRequired();
        builder.Property(s => s.CashierName).HasMaxLength(Sale.NameMaxLength).IsRequired();
        builder.Property(s => s.InvoiceDiscount).HasPrecision(18, 4);
        builder.Property(s => s.TaxRate).HasPrecision(9, 4);
        builder.Property(s => s.TaxAmount).HasPrecision(18, 4);
        builder.Property(s => s.ServiceChargeRate).HasPrecision(9, 4).HasDefaultValue(0m);
        builder.Property(s => s.ServiceChargeAmount).HasPrecision(18, 4).HasDefaultValue(0m);
        builder.Property(s => s.Total).HasPrecision(18, 4);
        builder.Property(s => s.DeliveryFee).HasPrecision(18, 2);
        builder.Property(s => s.TableName).HasMaxLength(60);
        builder.Property(s => s.DeliveryZoneName).HasMaxLength(100);
        builder.Property(s => s.DeliveryAddress).HasMaxLength(250);
        builder.Property(s => s.DriverName).HasMaxLength(Sale.NameMaxLength);
        builder.Property(s => s.ChangeGiven).HasPrecision(18, 4);
        builder.Ignore(s => s.CashAmount);
        builder.Ignore(s => s.CreditAmount);
        builder.Ignore(s => s.PaidAmount);
        builder.Ignore(s => s.ReturnedTotal);
        builder.Ignore(s => s.Status);

        builder.HasIndex(s => s.Number).IsUnique();
        builder.HasIndex(s => s.SubmissionId).IsUnique();
        builder.HasIndex(s => s.CreatedAtUtc);
        builder.HasIndex(s => s.CustomerId);
        builder.HasIndex(s => s.ShiftId);
        builder.HasOne<CashShift>().WithMany().HasForeignKey(s => s.ShiftId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Customer>().WithMany().HasForeignKey(s => s.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(s => s.WarehouseId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Items).WithOne().HasForeignKey("SaleId").OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(s => s.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(s => s.Returns).WithOne().HasForeignKey("SaleId").OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(s => s.Returns).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(s => s.Payments).WithOne().HasForeignKey("SaleId").OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(s => s.Payments).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
