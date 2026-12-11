using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Cash;
using POS.Domain.Expenses;

namespace POS.Infrastructure.Persistence.Configurations;

public sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses");
        builder.Property(e => e.Amount).HasPrecision(18, 4);
        builder.Property(e => e.Description).HasMaxLength(Expense.DescriptionMaxLength).IsRequired();
        builder.Property(e => e.UserName).HasMaxLength(Expense.NameMaxLength).IsRequired();
        builder.HasIndex(e => e.ExpenseDate);
        builder.HasIndex(e => e.CategoryId);
        builder.HasOne<ExpenseCategory>().WithMany().HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CashShift>().WithMany().HasForeignKey(e => e.ShiftId).OnDelete(DeleteBehavior.Restrict);
    }
}
