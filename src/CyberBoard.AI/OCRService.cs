using SkiaSharp;

namespace CyberBoard.AI;

public interface IOCRService
{
    Task<string> RecognizeAsync(SKBitmap image, CancellationToken cancellationToken = default);
    Task<string> RecognizeAsync(byte[] imageData, CancellationToken cancellationToken = default);
}

public class OCRService : IOCRService
{
    public Task<string> RecognizeAsync(SKBitmap image, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.Empty);
    }

    public Task<string> RecognizeAsync(byte[] imageData, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.Empty);
    }
}
