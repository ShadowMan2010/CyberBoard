using CyberBoard.Core.Models;

namespace CyberBoard.AI;

public interface IShapeBeautificationService
{
    Task<Shape> BeautifyAsync(IEnumerable<StylusPoint> roughStrokes, CancellationToken cancellationToken = default);
}

public class ShapeBeautificationService : IShapeBeautificationService
{
    public Task<Shape> BeautifyAsync(IEnumerable<StylusPoint> roughStrokes, CancellationToken cancellationToken = default)
    {
        var shape = new Shape
        {
            Points = roughStrokes.ToList()
        };
        return Task.FromResult(shape);
    }
}
