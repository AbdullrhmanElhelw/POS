using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Catalog;
using POS.Domain.Inventory;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(EntityTypeBuilder<StockBalance> builder)
    {
        builder.ToTable("StockBalances");
        builder.Property(b => b.Quantity).HasPrecision(18, 4);

        // Two simultaneous updates of one balance cannot both succeed: the second one sees a changed Version.
        builder.Property(b => b.Version).IsConcurrencyToken();

        builder.HasIndex(b => new { b.ProductId, b.WarehouseId }).IsUnique();
        builder.HasOne<Product>().WithMany().HasForeignKey(b => b.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(b => b.WarehouseId).OnDelete(DeleteBehavior.Restrict);
    }
}
