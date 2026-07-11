using CommunityToolkit.Mvvm.ComponentModel;

namespace CyberBoard.UI.ViewModels;

public partial class TitleBarViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _title = "CYBERBOARD";

    [ObservableProperty]
    private bool _isMaximized;

    [ObservableProperty]
    private bool _updateAvailable;
}
