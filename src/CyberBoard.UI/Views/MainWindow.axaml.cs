using Avalonia.Controls;
using Avalonia.Input;
using CyberBoard.UI.ViewModels;

namespace CyberBoard.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm) return;

        bool ctrl = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        bool shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);

        switch (e.Key)
        {
            case Key.Z when ctrl && !shift:
                if (vm.UndoCommand.CanExecute(null)) vm.UndoCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.Z when ctrl && shift:
                if (vm.RedoCommand.CanExecute(null)) vm.RedoCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.Y when ctrl:
                if (vm.RedoCommand.CanExecute(null)) vm.RedoCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.S when ctrl:
                if (vm.SaveCommand.CanExecute(null)) vm.SaveCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.O when ctrl:
                if (vm.OpenProjectCommand.CanExecute(null)) vm.OpenProjectCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.N when ctrl:
                if (vm.NewProjectCommand.CanExecute(null)) vm.NewProjectCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.OemPlus when ctrl:
                if (vm.ZoomInCommand.CanExecute(null)) vm.ZoomInCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.OemMinus when ctrl:
                if (vm.ZoomOutCommand.CanExecute(null)) vm.ZoomOutCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.D0 when ctrl:
                if (vm.ZoomResetCommand.CanExecute(null)) vm.ZoomResetCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.PageUp:
                if (vm.PreviousPageCommand.CanExecute(null)) vm.PreviousPageCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.PageDown:
                if (vm.NextPageCommand.CanExecute(null)) vm.NextPageCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.F11:
                WindowState = WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
                e.Handled = true;
                break;
        }
    }
}
