using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using CyberBoard.UI.ViewModels;

namespace CyberBoard.UI.Views;

public partial class SplashWindow : Window
{
    public event EventHandler? StartupComplete;

    public SplashWindow()
    {
        InitializeComponent();
        Loaded += OnLoadedAsync;
    }

    private async void OnLoadedAsync(object? sender, EventArgs e)
    {
        Opacity = 0;

        var startTime = DateTime.UtcNow;
        while ((DateTime.UtcNow - startTime).TotalMilliseconds < 400 && IsLoaded)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds / 400.0;
            Opacity = Math.Min(elapsed, 1.0);
            await Task.Delay(16);
        }
        Opacity = 1.0;

        _ = AnimateLoadingBar();

        if (DataContext is SplashWindowViewModel vm)
        {
            vm.StartupComplete += (_, _) =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    StartupComplete?.Invoke(this, EventArgs.Empty);
                });
            };

            await vm.RunStartupAsync();
        }
    }

    private async Task AnimateLoadingBar()
    {
        var bar = LoadingBar;
        if (bar == null) return;

        while (IsLoaded)
        {
            try
            {
                var maxWidth = 300.0;
                var minWidth = 30.0;

                bar.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
                bar.Width = minWidth;

                var start = DateTime.UtcNow;
                while ((DateTime.UtcNow - start).TotalMilliseconds < 1500 && IsLoaded)
                {
                    var t = (DateTime.UtcNow - start).TotalMilliseconds / 1500.0;
                    bar.Width = minWidth + (maxWidth - minWidth) * t;
                    await Task.Delay(16);
                }
                bar.Width = maxWidth;

                start = DateTime.UtcNow;
                while ((DateTime.UtcNow - start).TotalMilliseconds < 1500 && IsLoaded)
                {
                    var t = (DateTime.UtcNow - start).TotalMilliseconds / 1500.0;
                    bar.Width = maxWidth - (maxWidth - minWidth) * t;
                    await Task.Delay(16);
                }
                bar.Width = minWidth;
            }
            catch
            {
                break;
            }
        }
    }
}
