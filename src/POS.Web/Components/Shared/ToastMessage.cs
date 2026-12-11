namespace POS.Web.Components.Shared;

public sealed record ToastMessage(Guid Id, ToastKind Kind, string Text);
