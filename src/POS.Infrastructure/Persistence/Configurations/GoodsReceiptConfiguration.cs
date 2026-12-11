using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Inventory;
using POS.Domain.Purchasing;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
{
    public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
    {
        builder.ToTable("GoodsReceipts");
        builder.Property(r => r.Number).HasMaxLength(PurchaseOrder.NumberMaxLength).IsRequired();
        builder.Property(r => r.SupplierInvoiceNumber).HasMaxLength(GoodsReceipt.InvoiceNumberMaxLength);
        builder.Property(r => r.Total).HasPrecision(18, 4);

        builder.HasIndex(r => r.Number).IsUnique();
        builder.HasIndex(r => r.SupplierId);
        builder.HasOne(r => r.PurchaseOrder).WithMany().HasForeignKey(r => r.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Supplier>().WithMany().HasForeignKey(r => r.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Items).WithOne().HasForeignKey("GoodsReceiptId").OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(r => r.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
