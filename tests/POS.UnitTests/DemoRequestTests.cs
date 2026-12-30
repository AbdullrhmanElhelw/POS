using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Leads.Commands.SubmitDemoRequest;
using POS.Domain.Leads;
using POS.Infrastructure.Persistence.Seed;
using POS.UnitTests.Support;

namespace POS.UnitTests;

public sealed class DemoRequestTests
{
    [Fact]
    public async Task SubmitDemoRequest_persists_valid_request()
    {
        await using var app = await TestApp.CreateAsync();

        var result = await app.Sender.Send(new SubmitDemoRequestCommand(
            "أحمد علي",
            "01012345678",
            "مطعم النيل",
            3,
            "نحتاج ربط 3 فروع"));

        Assert.True(result.IsSuccess);
        Assert.True(result.Value > 0);

        var saved = await app.Db.DemoRequests.SingleAsync(x => x.Id == result.Value);
        Assert.Equal("أحمد علي", saved.ContactName);
        Assert.Equal("01012345678", saved.Phone);
        Assert.Equal("مطعم النيل", saved.BusinessName);
        Assert.Equal(3, saved.BranchCount);
        Assert.Equal("نحتاج ربط 3 فروع", saved.Notes);
    }

    [Theory]
    [InlineData("", "01012345678", "مطعم النيل", 1, DemoRequestErrors.ContactNameRequired)]
    [InlineData("أحمد", "", "مطعم النيل", 1, DemoRequestErrors.PhoneRequired)]
    [InlineData("أحمد", "01012345678", "", 1, DemoRequestErrors.BusinessNameRequired)]
    [InlineData("أحمد", "01012345678", "مطعم النيل", 0, DemoRequestErrors.BranchCountInvalid)]
    [InlineData("أحمد", "01012345678", "مطعم النيل", 501, DemoRequestErrors.BranchCountInvalid)]
    public async Task SubmitDemoRequest_rejects_invalid_inputs(
        string name,
        string phone,
        string business,
        int branches,
        string expectedError)
    {
        await using var app = await TestApp.CreateAsync();

        var result = await app.Sender.Send(new SubmitDemoRequestCommand(name, phone, business, branches, null));

        Assert.False(result.IsSuccess);
        Assert.Contains(expectedError, result.Errors);
    }

    [Fact]
    public async Task DatabaseSeeder_seeds_primary_branch_idempotently()
    {
        await using var app = await TestApp.CreateAsync();

        await DatabaseSeeder.SeedAsync(app.Db);
        await DatabaseSeeder.SeedAsync(app.Db);

        var branches = await app.Db.Branches.ToListAsync();
        Assert.Single(branches);
        Assert.Equal("BR-01", branches[0].Code);
        Assert.Equal("الفرع الرئيسي", branches[0].Name);
        Assert.True(branches[0].IsActive);
    }
}
