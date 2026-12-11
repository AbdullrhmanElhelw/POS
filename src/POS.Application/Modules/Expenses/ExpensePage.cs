using POS.Application.Common.Paging;

namespace POS.Application.Modules.Expenses;

/// <summary>One page of expenses plus the total of everything that matches the filter, not just this page.</summary>
public sealed record ExpensePage(PagedResult<ExpenseDto> Page, decimal TotalAmount);
