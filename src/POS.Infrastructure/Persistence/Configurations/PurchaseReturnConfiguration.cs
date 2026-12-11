using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class PurchaseReturnConfiguration : IEntityTypeConfiguration<PurchaseReturn>
{
    public void Configure(EntityTypeBuilder<PurchaseReturn> builder)
    {
        builder.ToTable("PurchaseReturns");
        builder.Property(r => r.Number).HasMaxLength(PurchaseOrder.NumberMaxLength).IsRequired();
        builder.Property(r => r.Reason).HasMaxLength(PurchaseReturn.ReasonMaxLength);
        builder.Property(r => r.Total).HasPrecision(18, 4);
        builder.HasIndex(r => r.Number).IsUnique();
        builder.HasIndex(r => r.SupplierId);
        builder.HasOne<Supplier>().WithMany().HasForeignKey(r => r.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(r => r.Items).WithOne().HasForeignKey("PurchaseReturnId").OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(r => r.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
