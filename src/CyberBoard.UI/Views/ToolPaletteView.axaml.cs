using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace CyberBoard.UI.Views;

public partial class ToolPaletteView : UserControl
{
    public ToolPaletteView()
    {
        InitializeComponent();
    }

    private void OnCategoryClick(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.Tag is string category)
        {
        }
    }

    private void OnToolClick(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.Tag is string tool)
        {
        }
    }
}
