namespace POS.Domain.Audit;

public enum AuditAction
{
    Created = 1,
    Updated = 2,
    Deleted = 3,
    LoginSucceeded = 4,
    LoginFailed = 5,
    LoginLockedOut = 6,
    Logout = 7,
}
