using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CyberBoard.Core.Services;

namespace CyberBoard.UI.ViewModels;

public partial class UpdateViewModel : ViewModelBase
{
    private readonly IUpdateService? _updateService;

    [ObservableProperty]
    private bool _updateAvailable;

    [ObservableProperty]
    private UpdateInfo? _updateInfo;

    [ObservableProperty]
    private double _downloadProgress;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isChecking;

    public UpdateViewModel() { }

    public UpdateViewModel(IUpdateService updateService)
    {
        _updateService = updateService;
    }

    [RelayCommand]
    private async System.Threading.Tasks.Task CheckForUpdateAsync()
    {
        if (_updateService is null) return;
        IsChecking = true;
        StatusMessage = "Checking for updates...";
        try
        {
            var info = await _updateService.CheckForUpdateAsync();
            if (info is not null)
            {
                UpdateAvailable = true;
                UpdateInfo = info;
                StatusMessage = $"Update {info.Version} available";
            }
            else
            {
                StatusMessage = "Application is up to date.";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Update check failed: {ex.Message}";
        }
        finally
        {
            IsChecking = false;
        }
    }

    [RelayCommand]
    private async System.Threading.Tasks.Task DownloadUpdateAsync()
    {
        if (_updateService is null || UpdateInfo is null) return;
        StatusMessage = "Downloading update...";
        try
        {
            var progress = new Progress<double>(p =>
            {
                DownloadProgress = p;
                StatusMessage = $"Downloading... {p:P0}";
            });
            await _updateService.DownloadUpdateAsync(UpdateInfo, progress: progress);
            StatusMessage = "Download complete. Restart to apply.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Download failed: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ApplyUpdate()
    {
        _updateService?.ApplyUpdate();
    }
}
