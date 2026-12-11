using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Cash;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CashMovementConfiguration : IEntityTypeConfiguration<CashMovement>
{
    public void Configure(EntityTypeBuilder<CashMovement> builder)
    {
        builder.ToTable("CashMovements");
        builder.Property(m => m.Amount).HasPrecision(18, 4);
        builder.Property(m => m.Reference).HasMaxLength(CashMovement.TextMaxLength);
        builder.Property(m => m.Note).HasMaxLength(CashMovement.TextMaxLength);
    }
}
