using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Catalog;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.Property(p => p.Name).HasMaxLength(Product.NameMaxLength).IsRequired();
        builder.Property(p => p.Sku).HasMaxLength(Product.SkuMaxLength).IsRequired();
        builder.Property(p => p.Barcode).HasMaxLength(Product.BarcodeMaxLength);
        builder.Property(p => p.ExtraBarcodes).HasMaxLength(Product.BarcodeMaxLength * Product.MaxExtraBarcodes + 10);
        builder.Property(p => p.TaxRatePercent).HasPrecision(9, 4);
        builder.Property(p => p.PackSize).HasPrecision(18, 4).HasDefaultValue(1m);
        builder.Property(p => p.PackName).HasMaxLength(30);
        builder.Property(p => p.ImageFileName).HasMaxLength(100);
        builder.Property(p => p.Description).HasMaxLength(Product.DescriptionMaxLength);
        builder.ComplexProperty(p => p.PurchaseCost, money => money.Property(m => m.Amount).HasColumnName("PurchaseCost").HasPrecision(18, 4));
        builder.ComplexProperty(p => p.SellingPrice, money => money.Property(m => m.Amount).HasColumnName("SellingPrice").HasPrecision(18, 4));
        builder.Property(p => p.SellingPrice2).HasPrecision(18, 4);
        builder.Property(p => p.SellingPrice3).HasPrecision(18, 4);
        builder.Property(p => p.SellingPrice4).HasPrecision(18, 4);
        builder.ComplexProperty(p => p.MinimumStock, stock => stock.Property(q => q.Value).HasColumnName("MinimumStock").HasPrecision(18, 4));

        builder.HasIndex(p => p.Sku).IsUnique().HasFilter("[Sku] <> ''");
        builder.HasIndex(p => p.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");
        builder.HasIndex(p => p.Name);

        builder.HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Brand).WithMany().HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Unit).WithMany().HasForeignKey(p => p.UnitId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(p => p.RecipeItems).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Ignore(p => p.HasRecipe);
    }
}
