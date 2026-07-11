using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using CyberBoard.Core.Services;

namespace CyberBoard.Storage;

public class GitHubUpdateService : IUpdateService, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly string _repositoryUrl;
    private readonly string _appDataDirectory;
    private readonly string _manifestPath;
    private readonly bool _checkPrerelease;
    private UpdateStatus _status;
    private CancellationTokenSource? _downloadCts;

    public event EventHandler<UpdateStatus>? StatusChanged;
    public event EventHandler<double>? DownloadProgressChanged;

    public string CurrentVersion { get; }

    public UpdateStatus Status
    {
        get => _status;
        private set
        {
            if (_status != value)
            {
                _status = value;
                StatusChanged?.Invoke(this, value);
            }
        }
    }

    public GitHubUpdateService(
        string currentVersion,
        string? repositoryUrl = null,
        string? appDataDirectory = null,
        bool checkPrerelease = false)
    {
        CurrentVersion = currentVersion;
        _repositoryUrl = repositoryUrl ?? "https://api.github.com/repos/ShadowMan2010/CyberBoard/releases/latest";
        _checkPrerelease = checkPrerelease;
        _appDataDirectory = appDataDirectory ?? GetDefaultAppDataDirectory();
        _manifestPath = Path.Combine(_appDataDirectory, "update-manifest.json");

        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.UserAgent.Add(
            new ProductInfoHeaderValue("CyberBoard", currentVersion));
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github.v3+json"));

        Directory.CreateDirectory(_appDataDirectory);

        var existingManifest = LoadManifest();
        if (existingManifest?.ApplyOnNextLaunch == true && existingManifest.IsStaged)
        {
            ApplyUpdateInternal(existingManifest);
        }
    }

    public async Task<UpdateInfo?> CheckForUpdateAsync(CancellationToken ct = default)
    {
        try
        {
            Status = UpdateStatus.Checking;

            var url = _checkPrerelease
                ? _repositoryUrl.Replace("/releases/latest", "/releases?per_page=1")
                : _repositoryUrl;

            var response = await _httpClient.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            var release = JsonSerializer.Deserialize<GitHubRelease>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (release == null)
            {
                Status = UpdateStatus.Idle;
                return null;
            }

            var releaseVersion = NormalizeVersion(release.TagName);
            var currentVersionNormalized = NormalizeVersion(CurrentVersion);

            if (!IsNewerVersion(releaseVersion, currentVersionNormalized))
            {
                Status = UpdateStatus.Idle;
                return null;
            }

            var platformId = PlatformHelper.GetPlatformIdentifier();
            var assetFileName = PlatformHelper.GetAssetFileName(platformId);
            var asset = release.Assets?.FirstOrDefault(a =>
                a.Name.Contains(platformId, StringComparison.OrdinalIgnoreCase) ||
                a.Name.Equals(assetFileName, StringComparison.OrdinalIgnoreCase));

            if (asset == null)
            {
                Status = UpdateStatus.Error;
                return null;
            }

            var updateInfo = new UpdateInfo(
                Version: releaseVersion,
                ReleaseNotes: release.Body ?? string.Empty,
                DownloadUrl: asset.BrowserDownloadUrl,
                FileSize: asset.Size,
                ReleasedAt: release.PublishedAt,
                IsMandatory: release.Prerelease == false && release.Draft == false);

            Status = UpdateStatus.Idle;
            return updateInfo;
        }
        catch (Exception)
        {
            Status = UpdateStatus.Error;
            return null;
        }
    }

    public async Task DownloadUpdateAsync(
        UpdateInfo update,
        CancellationToken ct = default,
        IProgress<double>? progress = null)
    {
        try
        {
            Status = UpdateStatus.Downloading;
            _downloadCts = CancellationTokenSource.CreateLinkedTokenSource(ct);

            var tempPath = Path.Combine(_appDataDirectory, $"CyberBoard-update-{update.Version}.tmp");
            var finalPath = Path.Combine(_appDataDirectory, $"CyberBoard-update-{update.Version}");

            using var response = await _httpClient.GetAsync(
                update.DownloadUrl,
                HttpCompletionOption.ResponseHeadersRead,
                _downloadCts.Token);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? update.FileSize;
            await using var contentStream = await response.Content.ReadAsStreamAsync(_downloadCts.Token);
            await using var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None);

            var buffer = new byte[8192];
            long totalRead = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, _downloadCts.Token)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), _downloadCts.Token);
                totalRead += bytesRead;

                if (totalBytes > 0)
                {
                    var progressValue = (double)totalRead / totalBytes * 100;
                    progress?.Report(progressValue);
                    DownloadProgressChanged?.Invoke(this, progressValue);
                }
            }

            await fileStream.FlushAsync(_downloadCts.Token);
            File.Move(tempPath, finalPath, true);

            var manifest = new UpdateManifest
            {
                StagedVersion = update.Version,
                StagedPackagePath = finalPath,
                DownloadedAt = DateTime.UtcNow,
                IsStaged = true,
                ApplyOnNextLaunch = true
            };

            SaveManifest(manifest);
            Status = UpdateStatus.Ready;
        }
        catch (OperationCanceledException)
        {
            Status = UpdateStatus.Idle;
            CleanupTempFiles();
            throw;
        }
        catch (Exception)
        {
            Status = UpdateStatus.Error;
            CleanupTempFiles();
            throw;
        }
        finally
        {
            _downloadCts?.Dispose();
            _downloadCts = null;
        }
    }

    public void ApplyUpdate()
    {
        var manifest = LoadManifest();
        if (manifest == null || !manifest.IsStaged || !manifest.ApplyOnNextLaunch)
        {
            return;
        }

        ApplyUpdateInternal(manifest);
    }

    private void ApplyUpdateInternal(UpdateManifest manifest)
    {
        try
        {
            if (string.IsNullOrEmpty(manifest.StagedPackagePath) || !File.Exists(manifest.StagedPackagePath))
            {
                return;
            }

            var currentExePath = Environment.ProcessPath;
            if (string.IsNullOrEmpty(currentExePath))
            {
                return;
            }

            var backupPath = currentExePath + ".backup";
            File.Copy(currentExePath, backupPath, true);

            try
            {
                var platformId = PlatformHelper.GetPlatformIdentifier();
                if (platformId.StartsWith("win"))
                {
                    var batPath = Path.Combine(_appDataDirectory, "apply-update.bat");
                    var batContent = $@"@echo off
timeout /t 2 /nobreak > nul
del ""{currentExePath}""
move ""{manifest.StagedPackagePath}"" ""{currentExePath}""
del ""{backupPath}""
del ""%~f0""";
                    File.WriteAllText(batPath, batContent);
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = batPath,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });
                }
                else
                {
                    File.Copy(manifest.StagedPackagePath, currentExePath, true);
                    File.Delete(backupPath);
                }

                manifest.IsStaged = false;
                manifest.ApplyOnNextLaunch = false;
                SaveManifest(manifest);
            }
            catch (Exception)
            {
                if (File.Exists(backupPath))
                {
                    File.Copy(backupPath, currentExePath, true);
                    File.Delete(backupPath);
                }
                throw;
            }
        }
        catch (Exception)
        {
            Status = UpdateStatus.Error;
        }
    }

    private void CleanupTempFiles()
    {
        try
        {
            var tempFiles = Directory.GetFiles(_appDataDirectory, "CyberBoard-update-*.tmp");
            foreach (var file in tempFiles)
            {
                File.Delete(file);
            }
        }
        catch
        {
        }
    }

    private UpdateManifest? LoadManifest()
    {
        try
        {
            if (!File.Exists(_manifestPath))
                return null;

            var json = File.ReadAllText(_manifestPath);
            return JsonSerializer.Deserialize<UpdateManifest>(json);
        }
        catch
        {
            return null;
        }
    }

    private void SaveManifest(UpdateManifest manifest)
    {
        try
        {
            var json = JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_manifestPath, json);
        }
        catch
        {
        }
    }

    private string NormalizeVersion(string version)
    {
        version = version.TrimStart('v', 'V');
        var parts = version.Split('-', 2);
        var semver = parts[0];
        var prerelease = parts.Length > 1 ? $"-{parts[1]}" : "";

        var segments = semver.Split('.');
        while (segments.Length < 3)
        {
            semver += ".0";
            segments = semver.Split('.');
        }

        return $"{segments[0]}.{segments[1]}.{segments[2]}{prerelease}";
    }

    private bool IsNewerVersion(string newVersion, string currentVersion)
    {
        var newParts = newVersion.Split('-', 2);
        var currentParts = currentVersion.Split('-', 2);

        var newSemver = newParts[0].Split('.');
        var currentSemver = currentParts[0].Split('.');

        for (int i = 0; i < 3; i++)
        {
            if (int.TryParse(newSemver[i], out var newNum) && int.TryParse(currentSemver[i], out var currentNum))
            {
                if (newNum > currentNum) return true;
                if (newNum < currentNum) return false;
            }
        }

        var newPrerelease = newParts.Length > 1 ? newParts[1] : null;
        var currentPrerelease = currentParts.Length > 1 ? currentParts[1] : null;

        if (newPrerelease == null && currentPrerelease != null) return true;
        if (newPrerelease != null && currentPrerelease == null) return false;

        return string.Compare(newPrerelease, currentPrerelease, StringComparison.Ordinal) > 0;
    }

    private string GetDefaultAppDataDirectory()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, "CyberBoard", "Updates");
    }

    public void Dispose()
    {
        _downloadCts?.Cancel();
        _downloadCts?.Dispose();
        _httpClient?.Dispose();
    }

    private class GitHubRelease
    {
        [JsonPropertyName("tag_name")]
        public string? TagName { get; set; }

        [JsonPropertyName("body")]
        public string? Body { get; set; }

        [JsonPropertyName("draft")]
        public bool Draft { get; set; }

        [JsonPropertyName("prerelease")]
        public bool Prerelease { get; set; }

        [JsonPropertyName("published_at")]
        public DateTime PublishedAt { get; set; }

        [JsonPropertyName("assets")]
        public GitHubAsset[]? Assets { get; set; }
    }

    private class GitHubAsset
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("browser_download_url")]
        public string BrowserDownloadUrl { get; set; } = string.Empty;

        [JsonPropertyName("size")]
        public long Size { get; set; }
    }
}