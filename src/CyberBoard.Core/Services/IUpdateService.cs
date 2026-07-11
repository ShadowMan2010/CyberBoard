using System;
using System.Threading;
using System.Threading.Tasks;

namespace CyberBoard.Core.Services;

public enum UpdateStatus { Idle, Checking, Downloading, Ready, Error }

public record UpdateInfo(
    string Version,
    string ReleaseNotes,
    string DownloadUrl,
    long FileSize,
    DateTime ReleasedAt,
    bool IsMandatory);

public interface IUpdateService
{
    UpdateStatus Status { get; }
    event EventHandler<UpdateStatus>? StatusChanged;
    event EventHandler<double>? DownloadProgressChanged;
    Task<UpdateInfo?> CheckForUpdateAsync(CancellationToken ct = default);
    Task DownloadUpdateAsync(UpdateInfo update, CancellationToken ct = default, IProgress<double>? progress = null);
    void ApplyUpdate();
    string CurrentVersion { get; }
}