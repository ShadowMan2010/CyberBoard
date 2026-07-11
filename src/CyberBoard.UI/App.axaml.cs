using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CyberBoard.UI.Services;
using CyberBoard.UI.ViewModels;
using CyberBoard.UI.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CyberBoard.UI;

public partial class App : Application
{
    public static IServiceProvider? ServiceProvider { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        services.RegisterCyberBoardServices();
        ServiceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var splash = new SplashWindow
            {
                DataContext = ServiceProvider.GetRequiredService<SplashWindowViewModel>()
            };
            desktop.MainWindow = splash;
            splash.Show();

            splash.StartupComplete += (_, _) =>
            {
                var mainWindow = new MainWindow
                {
                    DataContext = ServiceProvider.GetRequiredService<MainWindowViewModel>()
                };
                desktop.MainWindow = mainWindow;
                mainWindow.Show();
                splash.Close();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
