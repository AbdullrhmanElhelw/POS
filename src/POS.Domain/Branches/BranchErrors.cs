namespace POS.Domain.Branches;

/// <summary>Domain and validation error codes for branches and HQ synchronization.</summary>
public static class BranchErrors
{
    public const string NameRequired = "Branch.Name.Required";
    public const string NameTooLong = "Branch.Name.TooLong";
    public const string CodeRequired = "Branch.Code.Required";
    public const string CodeTooLong = "Branch.Code.TooLong";
    public const string CodeDuplicate = "Branch.Code.Duplicate";
    public const string NotFound = "Branch.NotFound";
    public const string PriceTierInvalid = "Branch.PriceTier.Invalid";
    public const string HqUrlRequired = "Branch.Sync.HqUrlRequired";
    public const string SyncKeyRequired = "Branch.Sync.KeyRequired";
    public const string SyncUnauthorized = "Branch.Sync.Unauthorized";
    public const string SyncNotHq = "Branch.Sync.NotHeadquarters";
    public const string SyncFailed = "Branch.Sync.Failed";
}
