using CyberBoard.Core.Models;

namespace CyberBoard.AI;

public interface IMathFormulaRecognitionService
{
    Task<string> RecognizeAsync(IEnumerable<StylusPoint> strokes, CancellationToken cancellationToken = default);
}

public class MathFormulaRecognitionService : IMathFormulaRecognitionService
{
    public Task<string> RecognizeAsync(IEnumerable<StylusPoint> strokes, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.Empty);
    }
}
