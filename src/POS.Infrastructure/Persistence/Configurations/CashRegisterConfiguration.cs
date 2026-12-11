using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Cash;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CashRegisterConfiguration : IEntityTypeConfiguration<CashRegister>
{
    public void Configure(EntityTypeBuilder<CashRegister> builder)
    {
        builder.ToTable("CashRegisters");
        builder.Property(r => r.Name).HasMaxLength(CashRegister.NameMaxLength).IsRequired();
        builder.HasIndex(r => r.Name).IsUnique();
    }
}
