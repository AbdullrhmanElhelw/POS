using POS.Domain.Common;

namespace POS.Domain.Leads;

/// <summary>Captures a prospective merchant demo or trial request submitted from the public landing page.</summary>
public sealed class DemoRequest : Entity
{
    public const int ContactNameMaxLength = 120;
    public const int PhoneMaxLength = 30;
    public const int BusinessNameMaxLength = 150;
    public const int NotesMaxLength = 500;

    private DemoRequest()
    {
    }

    public string ContactName { get; private set; } = string.Empty;

    public string Phone { get; private set; } = string.Empty;

    public string BusinessName { get; private set; } = string.Empty;

    public int BranchCount { get; private set; } = 1;

    public string? Notes { get; private set; }

    public static DemoRequest Create(
        string contactName,
        string phone,
        string businessName,
        int branchCount = 1,
        string? notes = null)
    {
        if (branchCount is < 1 or > 500)
        {
            throw new DomainException(DemoRequestErrors.BranchCountInvalid);
        }

        return new DemoRequest
        {
            ContactName = Text.Required(contactName, ContactNameMaxLength, DemoRequestErrors.ContactNameRequired, DemoRequestErrors.ContactNameTooLong),
            Phone = Text.Required(phone, PhoneMaxLength, DemoRequestErrors.PhoneRequired, DemoRequestErrors.PhoneTooLong),
            BusinessName = Text.Required(businessName, BusinessNameMaxLength, DemoRequestErrors.BusinessNameRequired, DemoRequestErrors.BusinessNameTooLong),
            BranchCount = branchCount,
            Notes = Text.Optional(notes, NotesMaxLength, DemoRequestErrors.NotesTooLong)
        };
    }
}
