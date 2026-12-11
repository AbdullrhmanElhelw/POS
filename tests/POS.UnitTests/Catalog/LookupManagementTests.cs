using POS.Application.Modules.Catalog.Lookups.Management;
using POS.Domain.Catalog;
using POS.UnitTests.Support;

namespace POS.UnitTests.Catalog;

public class LookupManagementTests : IAsyncLifetime
{
    private TestApp _app = null!;

    public async Task InitializeAsync() => _app = await TestApp.CreateAsync();

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Fact]
    public async Task Saves_a_new_brand_and_lists_it()
    {
        var saved = await _app.Sender.Send(new SaveLookupCommand(LookupKind.Brand, null, " Acme ", null));
        var list = await _app.Sender.Send(new ListLookupsQuery(LookupKind.Brand));

        Assert.True(saved.IsSuccess);
        Assert.Contains(list.Value!, r => r.Name == "Acme" && r.ProductCount == 0);
    }

    [Fact]
    public async Task Rejects_duplicate_names_and_empty_names()
    {
        await _app.Sender.Send(new SaveLookupCommand(LookupKind.Brand, null, "Acme", null));

        var duplicate = await _app.Sender.Send(new SaveLookupCommand(LookupKind.Brand, null, "Acme", null));
        var empty = await _app.Sender.Send(new SaveLookupCommand(LookupKind.Brand, null, "  ", null));

        Assert.Contains(CatalogErrors.LookupDuplicate, duplicate.Errors);
        Assert.False(empty.IsSuccess);
    }

    [Fact]
    public async Task Unit_requires_a_symbol()
    {
        var result = await _app.Sender.Send(new SaveLookupCommand(LookupKind.Unit, null, "Dozen", ""));

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task Deletes_an_unused_entry_but_not_a_missing_one()
    {
        await _app.Sender.Send(new SaveLookupCommand(LookupKind.Brand, null, "Temp", null));
        var id = (await _app.Sender.Send(new ListLookupsQuery(LookupKind.Brand))).Value!.Single(r => r.Name == "Temp").Id;

        var deleted = await _app.Sender.Send(new DeleteLookupCommand(LookupKind.Brand, id));
        var again = await _app.Sender.Send(new DeleteLookupCommand(LookupKind.Brand, id));

        Assert.True(deleted.IsSuccess);
        Assert.Contains(CatalogErrors.LookupNotFound, again.Errors);
    }
}
