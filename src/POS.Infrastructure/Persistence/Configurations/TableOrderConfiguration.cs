using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Sales;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class TableSectionConfiguration : IEntityTypeConfiguration<TableSection>
{
    public void Configure(EntityTypeBuilder<TableSection> builder)
    {
        builder.ToTable("TableSections");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(TableSection.NameMaxLength).IsRequired();
    }
}

public sealed class RestaurantTableConfiguration : IEntityTypeConfiguration<RestaurantTable>
{
    public void Configure(EntityTypeBuilder<RestaurantTable> builder)
    {
        builder.ToTable("RestaurantTables");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(RestaurantTable.NameMaxLength).IsRequired();
        builder.Property(t => t.Code).HasMaxLength(RestaurantTable.CodeMaxLength).IsRequired();
        builder.HasIndex(t => t.Code).IsUnique();
    }
}

public sealed class TableOrderConfiguration : IEntityTypeConfiguration<TableOrder>
{
    public void Configure(EntityTypeBuilder<TableOrder> builder)
    {
        builder.ToTable("TableOrders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.TableName).HasMaxLength(RestaurantTable.NameMaxLength).IsRequired();
        builder.Property(o => o.CashierName).HasMaxLength(Sale.NameMaxLength).IsRequired();
        builder.HasMany(o => o.Items).WithOne().HasForeignKey(i => i.TableOrderId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class TableOrderItemConfiguration : IEntityTypeConfiguration<TableOrderItem>
{
    public void Configure(EntityTypeBuilder<TableOrderItem> builder)
    {
        builder.ToTable("TableOrderItems");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.Sku).HasMaxLength(50).IsRequired();
        builder.Property(i => i.Quantity).HasPrecision(18, 4);
        builder.Property(i => i.UnitPrice).HasPrecision(18, 2);
        builder.Property(i => i.LineDiscount).HasPrecision(18, 2);
        builder.Property(i => i.TaxRatePercent).HasPrecision(5, 2);
        builder.Property(i => i.Note).HasMaxLength(200);
        builder.Property(i => i.PrintedQuantity).HasPrecision(18, 4);
        builder.Property(i => i.LastDeltaQuantity).HasPrecision(18, 4);
    }
}
