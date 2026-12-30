using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Leads;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class DemoRequestConfiguration : IEntityTypeConfiguration<DemoRequest>
{
    public void Configure(EntityTypeBuilder<DemoRequest> builder)
    {
        builder.ToTable("DemoRequests");
        builder.Property(d => d.ContactName).HasMaxLength(DemoRequest.ContactNameMaxLength).IsRequired();
        builder.Property(d => d.Phone).HasMaxLength(DemoRequest.PhoneMaxLength).IsRequired();
        builder.Property(d => d.BusinessName).HasMaxLength(DemoRequest.BusinessNameMaxLength).IsRequired();
        builder.Property(d => d.BranchCount).HasDefaultValue(1);
        builder.Property(d => d.Notes).HasMaxLength(DemoRequest.NotesMaxLength);
    }
}
