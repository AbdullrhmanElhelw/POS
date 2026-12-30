using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

/// <summary>Download links for one dataset in CSV, Excel and PDF.</summary>
public partial class ExportMenu
{
    private static readonly string[] Formats = ["csv", "xlsx", "pdf"];

    [Parameter, EditorRequired]
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Optional query string without the leading question mark, such as from=2026-01-01&amp;to=2026-01-31.</summary>
    [Parameter]
    public string? Query { get; set; }

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Inject]
    private ToastService Toasts { get; set; } = default!;

    private static string Label(string format) => format switch { "xlsx" => "Excel (.xlsx)", "pdf" => "PDF", _ => "CSV" };

    private string Url(string format) =>
        $"export/{Dataset}/{format}" + (string.IsNullOrEmpty(Query) ? string.Empty : "?" + Query);

    private void NotifyExport(string format) => Toasts.Success(L["Export.Started", Label(format)]);
}
