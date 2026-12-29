namespace POS.Domain.Settings;

/// <summary>Defines whether this installation runs standalone, as the central HQ, or as a local branch pulling from HQ.</summary>
public enum SystemNodeRole
{
    Standalone = 0,
    Headquarters = 1,
    Branch = 2,
}
