namespace CyberBoard.AI;

public interface IModelManager
{
    IReadOnlyList<AIModelInfo> InstalledModels { get; }
    Task<IReadOnlyList<AIModelInfo>> GetAvailableModelsAsync(CancellationToken cancellationToken = default);
    Task DownloadModelAsync(string modelId, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
    Task DeleteModelAsync(string modelId, CancellationToken cancellationToken = default);
    Task<AIModelInfo?> GetModelInfoAsync(string modelId, CancellationToken cancellationToken = default);
    Task<bool> IsModelInstalledAsync(string modelId, CancellationToken cancellationToken = default);
    Task<bool> CheckForUpdatesAsync(string modelId, CancellationToken cancellationToken = default);
    Task UpdateModelAsync(string modelId, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
    string GetModelPath(string modelId);
}

public class AIModelInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string? LatestVersion { get; set; }
    public string Description { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
    public string Sha256Hash { get; set; } = string.Empty;
    public AIModelCategory Category { get; set; }
    public bool IsInstalled { get; set; }
    public bool UpdateAvailable => LatestVersion != null && LatestVersion != Version;
}

public enum AIModelCategory
{
    HandwritingRecognition,
    MathFormulaRecognition,
    ShapeBeautification,
    OCR,
    MathSolver,
    Translation,
    Summarization
}

public class ModelManager : IModelManager
{
    private readonly string _modelsDirectory;
    private readonly string _manifestPath;
    private readonly HttpClient _httpClient;
    private readonly List<AIModelInfo> _installedModels = [];

    public IReadOnlyList<AIModelInfo> InstalledModels => _installedModels.AsReadOnly();

    public ModelManager(HttpClient httpClient, string? modelsDirectory = null)
    {
        _httpClient = httpClient;
        _modelsDirectory = modelsDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CyberBoard",
            "Models");
        _manifestPath = Path.Combine(_modelsDirectory, "manifest.json");
        Directory.CreateDirectory(_modelsDirectory);
    }

    public Task<IReadOnlyList<AIModelInfo>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<AIModelInfo>>(Array.Empty<AIModelInfo>());
    }

    public async Task DownloadModelAsync(string modelId, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var info = await GetModelInfoAsync(modelId, cancellationToken);
        if (info == null)
            throw new FileNotFoundException($"Model '{modelId}' not found.");

        var modelPath = GetModelPath(modelId);
        using var response = await _httpClient.GetAsync(info.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength ?? -1L;
        var totalRead = 0L;
        var buffer = new byte[8192];

        await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var fileStream = new FileStream(modelPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

        int bytesRead;
        while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
            totalRead += bytesRead;
            if (totalBytes > 0)
                progress?.Report((double)totalRead / totalBytes);
        }

        info.IsInstalled = true;
        _installedModels.RemoveAll(m => m.Id == modelId);
        _installedModels.Add(info);
        await SaveManifestAsync(cancellationToken);
    }

    public async Task DeleteModelAsync(string modelId, CancellationToken cancellationToken = default)
    {
        var modelPath = GetModelPath(modelId);
        if (File.Exists(modelPath))
            File.Delete(modelPath);

        _installedModels.RemoveAll(m => m.Id == modelId);
        await SaveManifestAsync(cancellationToken);
    }

    public Task<AIModelInfo?> GetModelInfoAsync(string modelId, CancellationToken cancellationToken = default)
    {
        var installed = _installedModels.FirstOrDefault(m => m.Id == modelId);
        return Task.FromResult(installed);
    }

    public Task<bool> IsModelInstalledAsync(string modelId, CancellationToken cancellationToken = default)
    {
        var path = GetModelPath(modelId);
        return Task.FromResult(File.Exists(path));
    }

    public Task<bool> CheckForUpdatesAsync(string modelId, CancellationToken cancellationToken = default)
    {
        var model = _installedModels.FirstOrDefault(m => m.Id == modelId);
        return Task.FromResult(model?.UpdateAvailable ?? false);
    }

    public async Task UpdateModelAsync(string modelId, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        await DeleteModelAsync(modelId, cancellationToken);
        await DownloadModelAsync(modelId, progress, cancellationToken);
    }

    public string GetModelPath(string modelId) => Path.Combine(_modelsDirectory, $"{modelId}.bin");

    private async Task SaveManifestAsync(CancellationToken cancellationToken)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(_installedModels);
        await File.WriteAllTextAsync(_manifestPath, json, cancellationToken);
    }
}
