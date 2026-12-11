using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Cash;
using POS.Domain.Sales;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class SalesReturnConfiguration : IEntityTypeConfiguration<SalesReturn>
{
    public void Configure(EntityTypeBuilder<SalesReturn> builder)
    {
        builder.ToTable("SalesReturns");
        builder.Property(r => r.Number).HasMaxLength(Sale.NumberMaxLength).IsRequired();
        builder.Property(r => r.UserName).HasMaxLength(Sale.NameMaxLength).IsRequired();
        builder.Property(r => r.Reason).HasMaxLength(SalesReturn.ReasonMaxLength);
        builder.Property(r => r.Total).HasPrecision(18, 4);
        builder.Property(r => r.DebtReduced).HasPrecision(18, 4);
        builder.Property(r => r.CashRefunded).HasPrecision(18, 4);
        builder.Property(r => r.AccountCredited).HasPrecision(18, 4);
        builder.HasIndex(r => r.Number).IsUnique();
        builder.HasIndex(r => r.CreatedAtUtc);
        builder.HasOne<CashShift>().WithMany().HasForeignKey(r => r.ShiftId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(r => r.Items).WithOne().HasForeignKey("SalesReturnId").OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(r => r.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
