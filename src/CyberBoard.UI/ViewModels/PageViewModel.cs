using CommunityToolkit.Mvvm.ComponentModel;

namespace CyberBoard.UI.ViewModels;

public partial class PageViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private int _pageIndex;

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private string _thumbnailPath = string.Empty;
}
