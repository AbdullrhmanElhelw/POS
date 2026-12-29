using POS.Domain.Common;

namespace POS.Domain.Settings;

/// <summary>A named kitchen/bar/station printer that categories or products can be routed to.</summary>
public sealed class KitchenPrinter : Entity
{
    public const int NameMaxLength = 100;
    public const int TargetMaxLength = 200;

    private KitchenPrinter()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public PrinterMode Mode { get; private set; } = PrinterMode.Windows;

    public string Target { get; private set; } = string.Empty;

    public int PaperMm { get; private set; } = 80;

    public bool IsActive { get; private set; } = true;

    public static KitchenPrinter Create(string name, PrinterMode mode, string target, int paperMm = 80, bool isActive = true)
    {
        var printer = new KitchenPrinter();
        printer.Update(name, mode, target, paperMm, isActive);
        return printer;
    }

    public void Update(string name, PrinterMode mode, string target, int paperMm, bool isActive)
    {
        Name = Text.Required(name, NameMaxLength, SettingsErrors.BusinessNameRequired, SettingsErrors.BusinessNameTooLong);
        Mode = mode == PrinterMode.Browser ? PrinterMode.Windows : mode;
        Target = Text.Required(target, TargetMaxLength, SettingsErrors.ContactTooLong, SettingsErrors.ContactTooLong);
        PaperMm = paperMm == 58 ? 58 : 80;
        IsActive = isActive;
        MarkUpdated();
    }
}
