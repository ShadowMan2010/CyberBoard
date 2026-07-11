namespace CyberBoard.AI;

public interface IAiAssistantPanel
{
    Task<string> SendAsync(string message, CancellationToken cancellationToken = default);
    IAsyncEnumerable<string> StreamAsync(string message, CancellationToken cancellationToken = default);
    IReadOnlyList<ChatMessage> GetHistory();
    void ClearHistory();
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class AiAssistantPanel : IAiAssistantPanel
{
    private readonly List<ChatMessage> _history = [];

    public Task<string> SendAsync(string message, CancellationToken cancellationToken = default)
    {
        _history.Add(new ChatMessage { Role = "user", Content = message });
        var reply = new ChatMessage { Role = "assistant", Content = string.Empty };
        _history.Add(reply);
        return Task.FromResult(reply.Content);
    }

    public async IAsyncEnumerable<string> StreamAsync(string message, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _history.Add(new ChatMessage { Role = "user", Content = message });
        _history.Add(new ChatMessage { Role = "assistant", Content = string.Empty });
        await Task.CompletedTask;
        yield return string.Empty;
    }

    public IReadOnlyList<ChatMessage> GetHistory() => _history.AsReadOnly();

    public void ClearHistory() => _history.Clear();
}
