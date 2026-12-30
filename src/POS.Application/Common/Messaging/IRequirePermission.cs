namespace POS.Application.Common.Messaging;

/// <summary>Implemented by requests that need the current user to hold a permission.</summary>
public interface IRequirePermission
{
    string Permission { get; }

    IReadOnlyList<string>? AlternativePermissions => null;
}
