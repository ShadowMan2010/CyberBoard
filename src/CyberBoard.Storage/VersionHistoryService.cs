using System.IO.Compression;
using System.Text.Json;
using CyberBoard.Core.Models;
using CyberBoard.Core.Services;

namespace CyberBoard.Storage;

public record VersionSnapshot(
    Guid Id,
    Guid ProjectId,
    string Description,
    DateTime CreatedAt,
    string FilePath,
    long FileSize);

public class VersionHistoryService
{
    private readonly IProjectService _projectService;
    private readonly string _snapshotRoot;

    public VersionHistoryService(IProjectService projectService)
    {
        _projectService = projectService;

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _snapshotRoot = Path.Combine(appData, "CyberBoard", "Snapshots");
        Directory.CreateDirectory(_snapshotRoot);
    }

    public async Task<VersionSnapshot> CreateSnapshotAsync(
        Project project,
        string? description = null,
        CancellationToken ct = default)
    {
        var snapshotId = Guid.NewGuid();
        var projectDir = Path.Combine(_snapshotRoot, project.Id.ToString());
        Directory.CreateDirectory(projectDir);

        var fileName = $"{snapshotId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.cboard";
        var filePath = Path.Combine(projectDir, fileName);

        CboardFileFormat.SaveToArchive(project, filePath);

        var fileInfo = new FileInfo(filePath);
        var snapshot = new VersionSnapshot(
            Id: snapshotId,
            ProjectId: project.Id,
            Description: description ?? string.Empty,
            CreatedAt: DateTime.UtcNow,
            FilePath: filePath,
            FileSize: fileInfo.Length);

        var manifestPath = GetManifestPath(project.Id);
        var manifest = await LoadManifestAsync(project.Id, ct);
        manifest.Snapshots.Add(snapshot);
        await SaveManifestAsync(manifest, project.Id, ct);

        return snapshot;
    }

    public async Task<List<VersionSnapshot>> GetSnapshotsAsync(
        Guid projectId,
        CancellationToken ct = default)
    {
        var manifest = await LoadManifestAsync(projectId, ct);
        return manifest.Snapshots
            .OrderByDescending(s => s.CreatedAt)
            .ToList();
    }

    public async Task<Project> RestoreSnapshotAsync(Guid snapshotId, CancellationToken ct = default)
    {
        var manifest = await FindManifestForSnapshotAsync(snapshotId, ct)
            ?? throw new InvalidOperationException($"Snapshot {snapshotId} not found");

        var snapshot = manifest.Snapshots.FirstOrDefault(s => s.Id == snapshotId)
            ?? throw new InvalidOperationException($"Snapshot {snapshotId} not found in manifest");

        if (!File.Exists(snapshot.FilePath))
            throw new FileNotFoundException($"Snapshot file not found: {snapshot.FilePath}");

        var project = CboardFileFormat.LoadFromArchive(snapshot.FilePath);

        if (!string.IsNullOrEmpty(project.FilePath))
        {
            await _projectService.SaveProjectAsync(project.Id, project.FilePath);
        }

        return project;
    }

    public async Task DeleteOldSnapshotsAsync(
        Guid projectId,
        int keepCount = 20,
        CancellationToken ct = default)
    {
        var manifest = await LoadManifestAsync(projectId, ct);
        var sorted = manifest.Snapshots.OrderByDescending(s => s.CreatedAt).ToList();

        var toDelete = sorted.Skip(keepCount).ToList();

        foreach (var snapshot in toDelete)
        {
            ct.ThrowIfCancellationRequested();

            if (File.Exists(snapshot.FilePath))
            {
                File.Delete(snapshot.FilePath);
            }

            manifest.Snapshots.Remove(snapshot);
        }

        await SaveManifestAsync(manifest, projectId, ct);

        var projectDir = Path.Combine(_snapshotRoot, projectId.ToString());
        if (Directory.Exists(projectDir) && !Directory.EnumerateFiles(projectDir).Any())
        {
            Directory.Delete(projectDir);
        }
    }

    private string GetManifestPath(Guid projectId)
    {
        var projectDir = Path.Combine(_snapshotRoot, projectId.ToString());
        Directory.CreateDirectory(projectDir);
        return Path.Combine(projectDir, "manifest.json");
    }

    private async Task<SnapshotManifest> LoadManifestAsync(Guid projectId, CancellationToken ct)
    {
        var manifestPath = GetManifestPath(projectId);

        if (!File.Exists(manifestPath))
            return new SnapshotManifest { ProjectId = projectId };

        using var stream = File.OpenRead(manifestPath);
        return await JsonSerializer.DeserializeAsync<SnapshotManifest>(stream, ProjectSerializer.DefaultOptions, ct)
            ?? new SnapshotManifest { ProjectId = projectId };
    }

    private async Task SaveManifestAsync(SnapshotManifest manifest, Guid projectId, CancellationToken ct)
    {
        var manifestPath = GetManifestPath(projectId);
        using var stream = File.Create(manifestPath);
        await JsonSerializer.SerializeAsync(stream, manifest, ProjectSerializer.DefaultOptions, ct);
    }

    private async Task<SnapshotManifest?> FindManifestForSnapshotAsync(Guid snapshotId, CancellationToken ct)
    {
        if (!Directory.Exists(_snapshotRoot))
            return null;

        foreach (var projectDir in Directory.GetDirectories(_snapshotRoot))
        {
            var manifestPath = Path.Combine(projectDir, "manifest.json");
            if (!File.Exists(manifestPath)) continue;

            var manifest = await LoadManifestAsync(
                Guid.Parse(Path.GetFileName(projectDir)), ct);

            if (manifest.Snapshots.Any(s => s.Id == snapshotId))
                return manifest;
        }

        return null;
    }

    private class SnapshotManifest
    {
        public Guid ProjectId { get; set; }
        public List<VersionSnapshot> Snapshots { get; set; } = [];
    }
}
