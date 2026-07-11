using CommunityToolkit.Mvvm.ComponentModel;

namespace CyberBoard.UI.ViewModels;

public partial class LayerViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private bool _isVisible = true;

    [ObservableProperty]
    private bool _isLocked;

    [ObservableProperty]
    private double _opacity = 1.0;

    [ObservableProperty]
    private bool _isSelected;
}
