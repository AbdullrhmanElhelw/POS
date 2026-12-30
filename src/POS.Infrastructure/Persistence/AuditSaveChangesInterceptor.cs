using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using POS.Application.Common.Abstractions;
using POS.Domain.Audit;
using POS.Domain.Common;

namespace POS.Infrastructure.Persistence;

/// <summary>
/// Records every created, changed or deleted entity in the audit log. Keys of new rows exist only after the save,
/// so the entries are written in a second save right after the first one.
/// </summary>
public sealed class AuditSaveChangesInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private static readonly HashSet<string> IgnoredProperties = [nameof(Entity.UpdatedAtUtc), nameof(Entity.CreatedAtUtc), "Version"];

    private List<PendingEntry> _pending = [];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        _pending = eventData.Context is null ? [] : Collect(eventData.Context.ChangeTracker);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var pending = _pending;
        _pending = [];
        if (pending.Count > 0 && eventData.Context is { } context)
        {
            foreach (var entry in pending)
            {
                context.Add(AuditLog.Record(currentUser.UserId, currentUser.UserName, entry.Action, entry.EntityType, entry.IdOf(), entry.Changes));
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData) => _pending = [];

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        _pending = [];
        return base.SaveChangesFailedAsync(eventData, cancellationToken);
    }

    private static List<PendingEntry> Collect(ChangeTracker tracker) =>
        tracker.Entries<Entity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => new PendingEntry(e.Entity, e.State switch
            {
                EntityState.Added => AuditAction.Created,
                EntityState.Deleted => AuditAction.Deleted,
                _ => AuditAction.Updated,
            }, e.Metadata.ClrType.Name, e.State == EntityState.Modified ? Describe(e) : null))
            .Where(e => e.Action != AuditAction.Updated || !string.IsNullOrWhiteSpace(e.Changes))
            .ToList();

    private static string? Describe(EntityEntry entry)
    {
        var lines = entry.Properties
            .Where(p => p.IsModified && !IgnoredProperties.Contains(p.Metadata.Name))
            .Select(p => string.Create(CultureInfo.InvariantCulture, $"{p.Metadata.Name}: {p.OriginalValue} -> {p.CurrentValue}"))
            .ToList();
        return lines.Count == 0 ? null : string.Join('\n', lines);
    }

    private sealed record PendingEntry(Entity Entity, AuditAction Action, string EntityType, string? Changes)
    {
        public int? IdOf() => Entity.Id == 0 ? null : Entity.Id;
    }
}
