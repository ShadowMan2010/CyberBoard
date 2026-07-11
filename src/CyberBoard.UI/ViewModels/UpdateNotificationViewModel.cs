using CommunityToolkit.Mvvm.ComponentModel;

namespace CyberBoard.UI.ViewModels;

public partial class UpdateNotificationViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _isvisible;

    [ObservableProperty]
    private string _version = string.Empty;

    [ObservableProperty]
    private string _releaseNotes = string.Empty;

    [ObservableProperty]
    private bool _isDownloading;

    [ObservableProperty]
    private double _downloadProgress;
}
