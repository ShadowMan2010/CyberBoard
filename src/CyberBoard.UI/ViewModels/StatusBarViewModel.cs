using CommunityToolkit.Mvvm.ComponentModel;

namespace CyberBoard.UI.ViewModels;

public partial class StatusBarViewModel : ViewModelBase
{
    [ObservableProperty]
    private double _zoomLevel = 100.0;

    [ObservableProperty]
    private double _cursorX;

    [ObservableProperty]
    private double _cursorY;

    [ObservableProperty]
    private string _currentPageInfo = "Page 1 / 1";

    [ObservableProperty]
    private string _currentToolName = "Pen";

    [ObservableProperty]
    private string _projectName = "Untitled";
}
