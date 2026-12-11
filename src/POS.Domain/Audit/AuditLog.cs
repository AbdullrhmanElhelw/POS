namespace POS.Domain.Audit;

/// <summary>
/// One recorded change: who changed what and when. Entries are written by the system only and are never edited or removed.
/// It deliberately does not derive from the shared entity base, so it is never audited itself.
/// </summary>
public sealed class AuditLog
{
    public const int NameMaxLength = 100;
    public const int ChangesMaxLength = 4000;

    private AuditLog()
    {
    }

    public long Id { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public Guid? UserId { get; private set; }

    public string UserName { get; private set; } = string.Empty;

    public AuditAction Action { get; private set; }

    public string EntityType { get; private set; } = string.Empty;

    public int? EntityId { get; private set; }

    /// <summary>For updates: the changed fields as "name: old -> new" lines. Empty for creations and deletions.</summary>
    public string? Changes { get; private set; }

    public static AuditLog Record(Guid? userId, string? userName, AuditAction action, string entityType, int? entityId, string? changes) => new()
    {
        OccurredAtUtc = DateTime.UtcNow,
        UserId = userId,
        UserName = Truncate(userName ?? string.Empty, NameMaxLength),
        Action = action,
        EntityType = Truncate(entityType, NameMaxLength),
        EntityId = entityId,
        Changes = changes is null ? null : Truncate(changes, ChangesMaxLength),
    };

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
}
