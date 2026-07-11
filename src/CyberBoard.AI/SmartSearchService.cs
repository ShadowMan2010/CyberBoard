using CyberBoard.Core.Models;

namespace CyberBoard.AI;

public interface ISmartSearchService
{
    Task<IReadOnlyList<SearchResult>> SearchAsync(string query, IEnumerable<Notebook> notebooks, CancellationToken cancellationToken = default);
}

public class SearchResult
{
    public Notebook Notebook { get; set; } = new();
    public Page? Page { get; set; }
    public string? MatchedText { get; set; }
    public double RelevanceScore { get; set; }
    public SearchMatchType MatchType { get; set; }
}

public enum SearchMatchType
{
    TextContent,
    Handwriting,
    MathFormula,
    ShapeLabel,
    Tag
}

public class SmartSearchService : ISmartSearchService
{
    public Task<IReadOnlyList<SearchResult>> SearchAsync(string query, IEnumerable<Notebook> notebooks, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
    }
}
