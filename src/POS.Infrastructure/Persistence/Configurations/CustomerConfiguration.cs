using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Customers;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.Property(c => c.Name).HasMaxLength(Customer.NameMaxLength).IsRequired();
        builder.Property(c => c.Phone).HasMaxLength(Customer.TextMaxLength);
        builder.Property(c => c.Email).HasMaxLength(Customer.TextMaxLength);
        builder.Property(c => c.Address).HasMaxLength(Customer.TextMaxLength);
        builder.Property(c => c.Group).HasMaxLength(Customer.TextMaxLength);
        builder.Property(c => c.Notes).HasMaxLength(Customer.NotesMaxLength);
        builder.Property(c => c.CreditLimit).HasPrecision(18, 4);
        builder.HasIndex(c => c.Name);
    }
}
