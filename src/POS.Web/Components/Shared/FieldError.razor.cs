using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

/// <summary>Shows the (localised) validation messages of one model property, right under its input.</summary>
public partial class FieldError<TValue> : IDisposable
{
    private EditContext? _context;
    private FieldIdentifier _field;

    [CascadingParameter]
    private EditContext? CurrentContext { get; set; }

    [Parameter, EditorRequired]
    public Expression<Func<TValue>> For { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override void OnParametersSet()
    {
        if (CurrentContext is null || ReferenceEquals(CurrentContext, _context))
        {
            return;
        }

        if (_context is not null)
        {
            _context.OnValidationStateChanged -= OnValidationStateChanged;
        }

        _context = CurrentContext;
        _field = FieldIdentifier.Create(For);
        _context.OnValidationStateChanged += OnValidationStateChanged;
    }

    public void Dispose()
    {
        if (_context is not null)
        {
            _context.OnValidationStateChanged -= OnValidationStateChanged;
        }
    }

    private IEnumerable<string> Messages() => _context?.GetValidationMessages(_field) ?? [];

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e) => _ = InvokeAsync(StateHasChanged);
}
