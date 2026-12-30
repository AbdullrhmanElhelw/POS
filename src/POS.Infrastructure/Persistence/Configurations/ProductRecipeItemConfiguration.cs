using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Catalog;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ProductRecipeItemConfiguration : IEntityTypeConfiguration<ProductRecipeItem>
{
    public void Configure(EntityTypeBuilder<ProductRecipeItem> builder)
    {
        builder.ToTable("ProductRecipeItems");
        builder.Property(r => r.Quantity).HasPrecision(18, 4);
        builder.HasIndex(r => new { r.ProductId, r.IngredientProductId }).IsUnique();

        builder.HasOne<Product>()
            .WithMany(p => p.RecipeItems)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.IngredientProduct)
            .WithMany()
            .HasForeignKey(r => r.IngredientProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
