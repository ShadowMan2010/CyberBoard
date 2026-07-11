using System;

namespace CyberBoard.Plugins;

public interface IPlugin : IDisposable
{
    Guid Id { get; }
    string Name { get; }
    string Version { get; }
    string Description { get; }
    string Author { get; }
    bool IsEnabled { get; set; }
    void Initialize(IPluginContext context);
    void OnDisabled();
}
