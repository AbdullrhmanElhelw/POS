using POS.Application.Common.Messaging;
using POS.Domain.Identity;

namespace POS.Application.Modules.Expenses.Expenses.Queries.SearchExpenses;

public sealed record SearchExpensesQuery : IQuery<ExpensePage>, IRequirePermission
{
    public const int MaxPageSize = 100;

    public string? Term { get; init; }
    public int? CategoryId { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    string IRequirePermission.Permission => Permissions.ExpensesView;
}
