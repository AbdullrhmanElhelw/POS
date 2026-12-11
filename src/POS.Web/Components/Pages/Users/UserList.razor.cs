using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Paging;
using POS.Application.Modules.Identity.Users;
using POS.Application.Modules.Identity.Users.Queries.SearchUsers;

namespace POS.Web.Components.Pages.Users;

public partial class UserList
{
    private PagedResult<UserDto>? _page;
    private string? _term;
    private bool _includeInactive = true;
    private int _pageNumber = 1;
    private int _pageSize = 20;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override Task InitializeAsync() => LoadAsync();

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
        var result = await Sender.Send(new SearchUsersQuery
        {
            Term = _term,
            IncludeInactive = _includeInactive,
            Page = _pageNumber,
            PageSize = _pageSize,
        });

        _page = result.Value;
    }
}
