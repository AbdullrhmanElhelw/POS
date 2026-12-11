using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Purchasing;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");
        builder.Property(s => s.Name).HasMaxLength(Supplier.NameMaxLength).IsRequired();
        builder.Property(s => s.Phone).HasMaxLength(Supplier.ContactMaxLength);
        builder.Property(s => s.Email).HasMaxLength(Supplier.ContactMaxLength);
        builder.Property(s => s.Address).HasMaxLength(Supplier.ContactMaxLength);
        builder.Property(s => s.TaxNumber).HasMaxLength(Supplier.ContactMaxLength);
        builder.HasIndex(s => s.Name);
    }
}
