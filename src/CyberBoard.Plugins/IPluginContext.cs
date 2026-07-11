using System;

namespace CyberBoard.Plugins;

public interface IPluginContext
{
    IServiceProvider Services { get; }
    T? GetService<T>() where T : class;
    void RegisterService<T>(T service) where T : class;
    string PluginDirectory { get; }
    string DataDirectory { get; }
}
