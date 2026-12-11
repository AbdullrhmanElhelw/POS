using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Catalog;
using POS.Domain.Inventory;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class StockCountConfiguration : IEntityTypeConfiguration<StockCount>
{
    public void Configure(EntityTypeBuilder<StockCount> builder)
    {
        builder.ToTable("StockCounts");
        builder.Property(c => c.Reference).HasMaxLength(StockCount.ReferenceMaxLength).IsRequired();
        builder.Property(c => c.Note).HasMaxLength(StockCount.NoteMaxLength);
        builder.HasIndex(c => c.Reference).IsUnique();
        builder.HasIndex(c => c.CreatedAtUtc);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(c => c.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Lines).WithOne().HasForeignKey("StockCountId").OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(c => c.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class StockCountLineConfiguration : IEntityTypeConfiguration<StockCountLine>
{
    public void Configure(EntityTypeBuilder<StockCountLine> builder)
    {
        builder.ToTable("StockCountLines");
        builder.Property(l => l.SystemQuantity).HasPrecision(18, 4);
        builder.Property(l => l.CountedQuantity).HasPrecision(18, 4);
        builder.Property(l => l.PostedDifference).HasPrecision(18, 4);
        builder.Ignore(l => l.Difference);
        builder.HasOne<Product>().WithMany().HasForeignKey(l => l.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
