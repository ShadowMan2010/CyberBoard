namespace CyberBoard.AI;

public interface IMathSolverService
{
    Task<string> SolveAsync(string expression, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetStepsAsync(string expression, CancellationToken cancellationToken = default);
}

public class MathSolverService : IMathSolverService
{
    public Task<string> SolveAsync(string expression, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.Empty);
    }

    public Task<IReadOnlyList<string>> GetStepsAsync(string expression, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}
