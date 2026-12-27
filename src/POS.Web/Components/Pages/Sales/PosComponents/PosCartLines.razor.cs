using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Web.Models;

namespace POS.Web.Components.Pages.Sales.PosComponents;

public partial class PosCartLines
{
    private readonly HashSet<int> _noteOpen = new();

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<PosCartLine> Cart { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<List<PosCartLine>> Held { get; set; } = [];
    [Parameter, EditorRequired] public ISet<int> DiscountOpen { get; set; } = new HashSet<int>();
    [Parameter, EditorRequired] public Func<decimal, string> FormatMoney { get; set; } = default!;
    [Parameter, EditorRequired] public Func<decimal, string> FormatNum { get; set; } = default!;

    [Parameter] public EventCallback OnHold { get; set; }
    [Parameter] public EventCallback OnRequestClear { get; set; }
    [Parameter] public EventCallback<int> OnResume { get; set; }
    [Parameter] public EventCallback<(PosCartLine Line, int Delta)> OnAdjustQuantity { get; set; }
    [Parameter] public EventCallback<(PosCartLine Line, ChangeEventArgs Args)> OnSetQuantity { get; set; }
    [Parameter] public EventCallback<int> OnOpenDiscount { get; set; }
    [Parameter] public EventCallback<PosCartLine> OnRemoveLine { get; set; }
    [Parameter] public EventCallback<(PosCartLine Line, ChangeEventArgs Args)> OnSetLineDiscount { get; set; }

    private void ToggleNote(int productId)
    {
        if (!_noteOpen.Remove(productId))
        {
            _noteOpen.Add(productId);
        }
    }
}
