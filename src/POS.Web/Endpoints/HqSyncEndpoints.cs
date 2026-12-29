using POS.Application.Modules.Branches;
using POS.Domain.Branches;

namespace POS.Web.Endpoints;

public static class HqSyncEndpoints
{
    public static IEndpointRouteBuilder MapHqSyncEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/hq/sync/package", async (HttpContext context, IBranchesSyncService syncService, CancellationToken ct) =>
        {
            var branchCode = context.Request.Headers["X-Branch-Code"].ToString();
            var syncKey = context.Request.Headers["X-Sync-Key"].ToString();

            var result = await syncService.BuildHqPackageAsync(branchCode, syncKey, ct);
            if (result.IsSuccess && result.Value is not null)
            {
                return Results.Ok(result.Value);
            }

            if (result.Errors.Contains(BranchErrors.SyncNotHq))
            {
                return Results.Conflict(new { errors = result.Errors });
            }

            return Results.Unauthorized();
        }).AllowAnonymous();

        return app;
    }
}
