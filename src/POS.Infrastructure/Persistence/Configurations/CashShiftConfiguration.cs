using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Cash;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CashShiftConfiguration : IEntityTypeConfiguration<CashShift>
{
    public void Configure(EntityTypeBuilder<CashShift> builder)
    {
        builder.ToTable("CashShifts");
        builder.Property(s => s.CashierName).HasMaxLength(CashShift.NameMaxLength).IsRequired();
        builder.Property(s => s.OpeningAmount).HasPrecision(18, 4);
        builder.Property(s => s.CountedAmount).HasPrecision(18, 4);
        builder.Property(s => s.BusinessDate);
        builder.Property(s => s.Version).IsConcurrencyToken();
        builder.Ignore(s => s.ExpectedAmount);
        builder.Ignore(s => s.Difference);

        builder.HasIndex(s => new { s.RegisterId, s.Status });
        builder.HasIndex(s => new { s.CashierUserId, s.Status });
        builder.HasIndex(s => s.CreatedAtUtc);
        builder.HasOne<CashRegister>().WithMany().HasForeignKey(s => s.RegisterId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Movements).WithOne().HasForeignKey("CashShiftId").OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(s => s.Movements).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
