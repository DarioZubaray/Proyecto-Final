namespace GUI.Web.Services;

public sealed class ToastMessage
{
    public required string Id { get; init; }
    public required string Text { get; init; }
    public required string Kind { get; init; }
}

public class ToastService
{
    private int _nextId = 1;

    public event Action? Changed;

    public List<ToastMessage> Items { get; } = new();

    public void Show(string text, string kind = "info")
    {
        var toast = new ToastMessage
        {
            Id = $"toast-{_nextId++}",
            Text = text,
            Kind = kind
        };

        Items.Add(toast);
        Changed?.Invoke();
        _ = DismissLater(toast);
    }

    public void Success(string text) => Show(text, "success");

    public void Error(string text) => Show(text, "error");

    public void Warning(string text) => Show(text, "warning");

    public void Remove(string id)
    {
        if (Items.RemoveAll(t => t.Id == id) > 0)
        {
            Changed?.Invoke();
        }
    }

    private async Task DismissLater(ToastMessage toast)
    {
        await Task.Delay(4000);
        Remove(toast.Id);
    }
}
