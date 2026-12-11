using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Catalog;
using POS.Domain.Sales;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SalesReturnItemConfiguration : IEntityTypeConfiguration<SalesReturnItem>
{
    public void Configure(EntityTypeBuilder<SalesReturnItem> builder)
    {
        builder.ToTable("SalesReturnItems");
        builder.Property(i => i.ProductName).HasMaxLength(Product.NameMaxLength).IsRequired();
        builder.Property(i => i.Quantity).HasPrecision(18, 4);
        builder.Property(i => i.Amount).HasPrecision(18, 4);
        builder.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
