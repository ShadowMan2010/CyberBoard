using CyberBoard.Core.Services;

namespace CyberBoard.Storage;

public class AutosaveService : IDisposable
{
    private readonly IProjectService _projectService;
    private readonly ISettingsService _settingsService;
    private CancellationTokenSource? _cts;
    private PeriodicTimer? _timer;
    private Task? _saveTask;
    private volatile bool _isDirty;
    private bool _disposed;

    public event EventHandler? SaveStarted;
    public event EventHandler? SaveCompleted;
    public event EventHandler<Exception>? SaveFailed;

    public bool IsDirty => _isDirty;
    public bool IsRunning => _saveTask is not null && !_saveTask.IsCompleted;

    public AutosaveService(IProjectService projectService, ISettingsService settingsService)
    {
        _projectService = projectService;
        _settingsService = settingsService;
    }

    public void MarkDirty()
    {
        _isDirty = true;
    }

    public void Start()
    {
        if (_saveTask is not null && !_saveTask.IsCompleted)
            return;

        var interval = _settingsService.AutoSaveEnabled
            ? Math.Max(1, _settingsService.AutoSaveIntervalSeconds)
            : 30;

        _cts = new CancellationTokenSource();
        _timer = new PeriodicTimer(TimeSpan.FromSeconds(interval));
        _saveTask = RunAutosaveLoopAsync(_cts.Token);
    }

    public void Stop()
    {
        _cts?.Cancel();
        _timer?.Dispose();
        try
        {
            _saveTask?.Wait(TimeSpan.FromSeconds(5));
        }
        catch (OperationCanceledException)
        {
        }

        _cts?.Dispose();
        _cts = null;
        _timer = null;
        _saveTask = null;
    }

    public async Task SaveNowAsync(CancellationToken ct = default)
    {
        if (!_isDirty) return;
        await PerformSaveAsync(ct);
    }

    private async Task RunAutosaveLoopAsync(CancellationToken ct)
    {
        try
        {
            while (await _timer!.WaitForNextTickAsync(ct))
            {
                if (_isDirty)
                {
                    await PerformSaveAsync(ct);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task PerformSaveAsync(CancellationToken ct)
    {
        SaveStarted?.Invoke(this, EventArgs.Empty);

        try
        {
            var projects = await _projectService.GetAllProjectsAsync();
            foreach (var project in projects)
            {
                ct.ThrowIfCancellationRequested();

                if (string.IsNullOrEmpty(project.FilePath))
                    continue;

                var tempPath = project.FilePath + ".autosave.tmp";
                var backupPath = project.FilePath + ".backup";

                try
                {
                    await _projectService.SaveProjectAsync(project.Id, tempPath);

                    if (File.Exists(project.FilePath))
                    {
                        File.Copy(project.FilePath, backupPath, overwrite: true);
                    }

                    File.Move(tempPath, project.FilePath, overwrite: true);

                    if (File.Exists(backupPath))
                    {
                        File.Delete(backupPath);
                    }
                }
                finally
                {
                    if (File.Exists(tempPath))
                    {
                        try { File.Delete(tempPath); } catch { }
                    }
                }
            }

            _isDirty = false;
            SaveCompleted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            SaveFailed?.Invoke(this, ex);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        Stop();
        _cts?.Dispose();
        GC.SuppressFinalize(this);
    }
}
