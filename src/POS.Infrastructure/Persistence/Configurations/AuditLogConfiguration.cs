using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Audit;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.Property(a => a.UserName).HasMaxLength(AuditLog.NameMaxLength).IsRequired();
        builder.Property(a => a.EntityType).HasMaxLength(AuditLog.NameMaxLength).IsRequired();
        builder.Property(a => a.Changes).HasMaxLength(AuditLog.ChangesMaxLength);
        builder.HasIndex(a => a.OccurredAtUtc);
        builder.HasIndex(a => new { a.EntityType, a.EntityId });
    }
}
