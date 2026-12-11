using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Audit;
using POS.Application.Modules.Audit.Queries.SearchAuditLog;
using POS.Domain.Audit;

namespace POS.Web.Components.Pages.Audit;

public partial class AuditLogPage
{
    private PagedResult<AuditLogDto>? _page;
    private IReadOnlyList<string> _errors = [];
    private string? _term;
    private int _pageNumber = 1;
    private int _pageSize = 25;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

    private static string ActionClass(AuditAction action) => action switch
    {
        AuditAction.Created => "badge-green",
        AuditAction.Deleted or AuditAction.LoginFailed or AuditAction.LoginLockedOut => "badge-red",
        AuditAction.LoginSucceeded or AuditAction.Logout => "badge-gray",
        _ => "badge-amber",
    };

    private async Task SearchAsync()
    {
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task GoToPageAsync(int page)
    {
        _pageNumber = page;
        await LoadAsync();
    }

    private async Task ChangePageSizeAsync(int pageSize)
    {
        _pageSize = pageSize;
        _pageNumber = 1;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var result = await Sender.Send(new SearchAuditLogQuery { Term = _term, Page = _pageNumber, PageSize = _pageSize });
        _errors = result.Errors;
        _page = result.Value;
    }
}
