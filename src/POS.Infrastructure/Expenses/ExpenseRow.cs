using POS.Domain.Expenses;

namespace POS.Infrastructure.Expenses;

/// <summary>Query shape that can be filtered in SQL before it is mapped to a DTO.</summary>
internal sealed class ExpenseRow
{
    public int Id { get; init; }
    public int CategoryId { get; init; }
    public DateTime ExpenseDate { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public ExpenseMethod Method { get; init; }
    public string Description { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public ExpenseStatus Status { get; init; }
}
