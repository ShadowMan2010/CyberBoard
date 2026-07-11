using CyberBoard.Core.Models;

namespace CyberBoard.AI;

public interface IHandwritingRecognitionService
{
    Task<string> RecognizeAsync(IEnumerable<StylusPoint> strokes, CancellationToken cancellationToken = default);
}

public class HandwritingRecognitionService : IHandwritingRecognitionService
{
    public Task<string> RecognizeAsync(IEnumerable<StylusPoint> strokes, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.Empty);
    }
}
