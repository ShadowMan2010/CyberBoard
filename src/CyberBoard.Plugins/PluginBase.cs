using System;

namespace CyberBoard.Plugins;

public abstract class PluginBase : IPlugin
{
    private bool _disposed;

    public Guid Id { get; protected set; } = Guid.NewGuid();
    public string Name { get; protected set; } = string.Empty;
    public string Version { get; protected set; } = "1.0.0";
    public string Description { get; protected set; } = string.Empty;
    public string Author { get; protected set; } = string.Empty;
    public bool IsEnabled { get; set; }

    public IPluginContext Context { get; private set; }

    public virtual void Initialize(IPluginContext context)
    {
        Context = context;
        IsEnabled = true;
    }

    public virtual void OnDisabled()
    {
        IsEnabled = false;
    }

    public virtual void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        if (IsEnabled)
            OnDisabled();
    }
}
