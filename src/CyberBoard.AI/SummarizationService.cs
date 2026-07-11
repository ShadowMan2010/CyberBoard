namespace CyberBoard.AI;

public interface ISummarizationService
{
    Task<string> SummarizeAsync(string text, CancellationToken cancellationToken = default);
    Task<string> SummarizeAsync(string text, int maxLength, CancellationToken cancellationToken = default);
}

public class SummarizationService : ISummarizationService
{
    public Task<string> SummarizeAsync(string text, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(text);
    }

    public Task<string> SummarizeAsync(string text, int maxLength, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(text);
    }
}
