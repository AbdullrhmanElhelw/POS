using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Catalog;
using POS.Domain.Sales;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.Property(i => i.TaxRatePercent).HasPrecision(9, 4);
        builder.ToTable("SaleItems");
        builder.Property(i => i.ProductName).HasMaxLength(Product.NameMaxLength).IsRequired();
        builder.Property(i => i.Sku).HasMaxLength(Product.SkuMaxLength).IsRequired();
        builder.Property(i => i.UnitSymbol).HasMaxLength(20).IsRequired();
        builder.Property(i => i.Note).HasMaxLength(200);
        builder.Property(i => i.Quantity).HasPrecision(18, 4);
        builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        builder.Property(i => i.UnitCost).HasPrecision(18, 4);
        builder.Property(i => i.Discount).HasPrecision(18, 4);
        builder.Property(i => i.ReturnedQuantity).HasPrecision(18, 4);
        builder.Property(i => i.ReturnedAmount).HasPrecision(18, 4);
        builder.Ignore(i => i.RemainingQuantity);
        builder.Ignore(i => i.LineTotal);
        builder.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
