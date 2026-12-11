namespace POS.Domain.Common;

/// <summary>Base of every entity: identity plus audit timestamps that only the entity itself changes.</summary>
public abstract class Entity
{
    public int Id { get; private set; }

    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; private set; }

    protected void MarkUpdated() => UpdatedAtUtc = DateTime.UtcNow;
}
