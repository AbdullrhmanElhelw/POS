namespace POS.Web.Components.Shared;

/// <summary>Per-circuit queue of short messages. It lives across page changes so a toast raised on save is still shown on the list page.</summary>
public sealed class ToastService
{
    private readonly List<ToastMessage> _messages = [];

    public event Action? Changed;

    public IReadOnlyList<ToastMessage> Messages => _messages;

    public void Success(string text) => Add(ToastKind.Success, text);

    public void Error(string text) => Add(ToastKind.Error, text);

    public void Info(string text) => Add(ToastKind.Info, text);

    public void Dismiss(Guid id)
    {
        if (_messages.RemoveAll(m => m.Id == id) > 0)
        {
            Changed?.Invoke();
        }
    }

    private void Add(ToastKind kind, string text)
    {
        _messages.Add(new ToastMessage(Guid.NewGuid(), kind, text));
        Changed?.Invoke();
    }
}
