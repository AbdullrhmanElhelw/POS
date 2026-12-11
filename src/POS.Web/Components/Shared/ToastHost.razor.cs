using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace POS.Web.Components.Shared;

/// <summary>Renders the toast queue and removes each message after a few seconds.</summary>
public partial class ToastHost : IDisposable
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(5);
    private readonly HashSet<Guid> _scheduled = [];

    [Inject]
    private ToastService Toasts { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResource> L { get; set; } = default!;

    protected override void OnInitialized() => Toasts.Changed += OnChanged;

    public void Dispose() => Toasts.Changed -= OnChanged;

    private static string ToastClass(ToastKind kind) => kind switch
    {
        ToastKind.Success => "toast toast-success",
        ToastKind.Error => "toast toast-error",
        _ => "toast toast-info",
    };

    private void OnChanged()
    {
        foreach (var message in Toasts.Messages.Where(m => _scheduled.Add(m.Id)).ToList())
        {
            var id = message.Id;
            _ = Task.Delay(Lifetime).ContinueWith(_ => InvokeAsync(() => Toasts.Dismiss(id)));
        }

        _ = InvokeAsync(StateHasChanged);
    }
}
