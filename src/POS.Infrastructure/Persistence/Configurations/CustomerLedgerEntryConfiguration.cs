using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Customers;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CustomerLedgerEntryConfiguration : IEntityTypeConfiguration<CustomerLedgerEntry>
{
    public void Configure(EntityTypeBuilder<CustomerLedgerEntry> builder)
    {
        builder.ToTable("CustomerLedgerEntries");
        builder.Property(e => e.Amount).HasPrecision(18, 4);
        builder.Property(e => e.Reference).HasMaxLength(CustomerLedgerEntry.TextMaxLength);
        builder.Property(e => e.Note).HasMaxLength(CustomerLedgerEntry.TextMaxLength);
        builder.HasIndex(e => e.CustomerId);
        builder.HasOne<Customer>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }
}
