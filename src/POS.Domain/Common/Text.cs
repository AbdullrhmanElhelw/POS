
namespace POS.Domain.Common;

/// <summary>Normalization and checks shared by entities for free-text fields.</summary>
internal static class Text
{
    public static string Required(string? value, int maxLength, string requiredError, string tooLongError)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw new DomainException(requiredError);
        }

        return trimmed.Length > maxLength ? throw new DomainException(tooLongError) : trimmed;
    }

    public static string? Optional(string? value, int maxLength, string tooLongError)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return trimmed.Length > maxLength ? throw new DomainException(tooLongError) : trimmed;
    }
}
