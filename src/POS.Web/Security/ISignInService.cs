namespace POS.Web.Security;

public interface ISignInService
{
    Task<SignInOutcome> SignInAsync(string userName, string password, bool rememberMe);
}
