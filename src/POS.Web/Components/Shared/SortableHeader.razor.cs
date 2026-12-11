using Microsoft.AspNetCore.Components;

namespace POS.Web.Components.Shared;

public partial class SortableHeader<TField> where TField : struct, Enum
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public TField Field { get; set; }

    [Parameter, EditorRequired]
    public TField CurrentField { get; set; }

    [Parameter]
    public bool Descending { get; set; }

    [Parameter, EditorRequired]
    public EventCallback<TField> OnSort { get; set; }

    private bool IsSorted => EqualityComparer<TField>.Default.Equals(Field, CurrentField);

    private Task OnClickAsync() => OnSort.InvokeAsync(Field);
}
