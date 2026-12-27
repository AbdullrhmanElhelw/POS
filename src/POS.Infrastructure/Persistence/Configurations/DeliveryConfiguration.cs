using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Delivery;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class DeliveryZoneConfiguration : IEntityTypeConfiguration<DeliveryZone>
{
    public void Configure(EntityTypeBuilder<DeliveryZone> builder)
    {
        builder.ToTable("DeliveryZones");
        builder.HasKey(z => z.Id);
        builder.Property(z => z.Name).HasMaxLength(DeliveryZone.NameMaxLength).IsRequired();
        builder.Property(z => z.Fee).HasPrecision(18, 2);
    }
}

public sealed class DeliveryDriverConfiguration : IEntityTypeConfiguration<DeliveryDriver>
{
    public void Configure(EntityTypeBuilder<DeliveryDriver> builder)
    {
        builder.ToTable("DeliveryDrivers");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Name).HasMaxLength(DeliveryDriver.NameMaxLength).IsRequired();
        builder.Property(d => d.Phone).HasMaxLength(DeliveryDriver.PhoneMaxLength);
    }
}
