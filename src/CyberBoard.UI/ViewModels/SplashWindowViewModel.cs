using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Threading;

namespace CyberBoard.UI.ViewModels;

public partial class SplashWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _isLoading = true;

    [ObservableProperty]
    private string _loadingMessage = "Initializing system...";

    [ObservableProperty]
    private string _versionText = "v1.0.0-dev";

    public event EventHandler? StartupComplete;

    public async Task RunStartupAsync()
    {
        IsLoading = true;

        LoadingMessage = "Initializing core systems...";
        await Task.Delay(400);

        LoadingMessage = "Loading cyberpunk theme...";
        await Task.Delay(400);

        LoadingMessage = "Preparing digital canvas...";
        await Task.Delay(400);

        LoadingMessage = "Checking for updates...";
        await Task.Delay(300);

        LoadingMessage = "Ready.";
        await Task.Delay(200);

        IsLoading = false;

        Dispatcher.UIThread.Post(() => StartupComplete?.Invoke(this, EventArgs.Empty));
    }
}
