namespace CyberBoard.AI;

public interface ITranslationService
{
    Task<string> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default);
    Task<string> TranslateAsync(string text, string sourceLanguage, string targetLanguage, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetSupportedLanguagesAsync(CancellationToken cancellationToken = default);
}

public class TranslationService : ITranslationService
{
    public Task<string> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(text);
    }

    public Task<string> TranslateAsync(string text, string sourceLanguage, string targetLanguage, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(text);
    }

    public Task<IReadOnlyList<string>> GetSupportedLanguagesAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}
