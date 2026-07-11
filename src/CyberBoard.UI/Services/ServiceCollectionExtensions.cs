using CyberBoard.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CyberBoard.UI.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterCyberBoardServices(this IServiceCollection services)
    {
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<SplashWindowViewModel>();
        services.AddTransient<ToolPaletteViewModel>();
        services.AddTransient<PagePanelViewModel>();
        services.AddTransient<UpdateViewModel>();
        services.AddTransient<TitleBarViewModel>();
        services.AddTransient<StatusBarViewModel>();
        services.AddTransient<UpdateNotificationViewModel>();

        return services;
    }
}
