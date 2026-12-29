using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Branches;
using POS.Domain.Catalog;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");
        builder.Property(b => b.Name).HasMaxLength(Branch.NameMaxLength).IsRequired();
        builder.Property(b => b.Code).HasMaxLength(Branch.CodeMaxLength).IsRequired();
        builder.Property(b => b.SyncKey).HasMaxLength(Branch.SyncKeyMaxLength).IsRequired();
        builder.Property(b => b.PriceTier).HasDefaultValue(PriceTier.Tier1);
        builder.Property(b => b.IsActive).HasDefaultValue(true);

        builder.HasIndex(b => b.Code).IsUnique();
    }
}
