using POS.Domain.Catalog;
using POS.Domain.Common;

namespace POS.Domain.Branches;

/// <summary>Represents a restaurant branch managed by HQ with its own selling price tier and pull-sync key.</summary>
public sealed class Branch : Entity
{
    public const int NameMaxLength = 120;
    public const int CodeMaxLength = 30;
    public const int SyncKeyMaxLength = 64;

    private Branch()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    public PriceTier PriceTier { get; private set; } = PriceTier.Tier1;

    public string SyncKey { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public DateTime? LastSyncedAtUtc { get; private set; }

    public static Branch Create(string name, string code, PriceTier priceTier, bool isActive = true, string? syncKey = null)
    {
        var branch = new Branch();
        branch.Update(name, code, priceTier, isActive);
        branch.SyncKey = string.IsNullOrWhiteSpace(syncKey)
            ? GenerateSyncKey()
            : Text.Required(syncKey, SyncKeyMaxLength, BranchErrors.SyncKeyRequired, BranchErrors.SyncKeyRequired);
        return branch;
    }

    public void Update(string name, string code, PriceTier priceTier, bool isActive)
    {
        if (!Enum.IsDefined(priceTier))
        {
            throw new DomainException(BranchErrors.PriceTierInvalid);
        }

        Name = Text.Required(name, NameMaxLength, BranchErrors.NameRequired, BranchErrors.NameTooLong);
        Code = Text.Required(code, CodeMaxLength, BranchErrors.CodeRequired, BranchErrors.CodeTooLong).ToUpperInvariant();
        PriceTier = priceTier;
        IsActive = isActive;
        MarkUpdated();
    }

    public void RegenerateSyncKey()
    {
        SyncKey = GenerateSyncKey();
        MarkUpdated();
    }

    public void MarkSynced(DateTime syncedAtUtc)
    {
        LastSyncedAtUtc = syncedAtUtc;
        MarkUpdated();
    }

    private static string GenerateSyncKey() => Guid.NewGuid().ToString("N");
}
