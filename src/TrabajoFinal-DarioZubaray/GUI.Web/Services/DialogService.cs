namespace GUI.Web.Services;

public sealed class DialogRequest
{
    public required string Title { get; init; }
    public required string Message { get; init; }
    public string ConfirmText { get; init; } = "OK";
    public string? CancelText { get; init; }
    public TaskCompletionSource<bool> Completion { get; } = new();
}

public class DialogService
{
    public event Func<DialogRequest, Task>? OnRequest;

    public Task<bool> ConfirmAsync(string title, string message, string confirmText = "OK", string? cancelText = null)
    {
        if (OnRequest == null)
        {
            return Task.FromResult(true);
        }

        var request = new DialogRequest
        {
            Title = title,
            Message = message,
            ConfirmText = confirmText,
            CancelText = cancelText
        };

        _ = OnRequest.Invoke(request);
        return request.Completion.Task;
    }

    public Task AlertAsync(string message, string title = "")
    {
        return ConfirmAsync(title, message, "OK");
    }
}
