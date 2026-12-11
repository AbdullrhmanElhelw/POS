using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Purchasing;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        builder.ToTable("SupplierPayments");
        builder.Property(p => p.Amount).HasPrecision(18, 4);
        builder.Property(p => p.Method).HasMaxLength(SupplierPayment.TextMaxLength);
        builder.Property(p => p.Reference).HasMaxLength(SupplierPayment.TextMaxLength);
        builder.Property(p => p.Note).HasMaxLength(SupplierPayment.TextMaxLength);
        builder.HasIndex(p => p.SupplierId);
        builder.HasOne<Supplier>().WithMany().HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
    }
}
