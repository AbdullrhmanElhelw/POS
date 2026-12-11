using System.Globalization;

namespace POS.Web.Components;

public partial class App
{
    private static string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    private static string Direction => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "rtl" : "ltr";
}
