using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Loader;

namespace CyberBoard.Plugins;

public class PluginManager : IDisposable
{
    private readonly string _pluginsDirectory;
    private readonly ConcurrentDictionary<Guid, PluginLoadContext> _loadedPlugins = new();
    private readonly ConcurrentDictionary<Guid, IPlugin> _pluginInstances = new();
    private readonly PluginLoader _loader;

    public event Action<IPlugin> PluginLoaded;
    public event Action<IPlugin> PluginUnloaded;
    public IReadOnlyDictionary<Guid, IPlugin> Plugins => (IReadOnlyDictionary<Guid, IPlugin>)_pluginInstances;

    public PluginManager(string pluginsDirectory)
    {
        _pluginsDirectory = pluginsDirectory;
        _loader = new PluginLoader();
    }

    public IReadOnlyList<IPlugin> LoadAll()
    {
        if (!Directory.Exists(_pluginsDirectory))
            return Array.Empty<IPlugin>();

        var results = new List<IPlugin>();
        foreach (var dll in Directory.EnumerateFiles(_pluginsDirectory, "*.dll", SearchOption.AllDirectories))
        {
            var plugin = LoadFromAssembly(dll);
            if (plugin != null)
                results.Add(plugin);
        }
        return results;
    }

    public IPlugin? LoadFromAssembly(string assemblyPath)
    {
        var context = _loader.LoadAssembly(assemblyPath);
        if (context == null)
            return null;

        var plugin = context.Plugin;
        if (plugin == null)
        {
            context.Context.Unload();
            return null;
        }

        _loadedPlugins[plugin.Id] = new PluginLoadContext(context.AssemblyPath, context.Context, plugin);
        _pluginInstances[plugin.Id] = plugin;
        PluginLoaded?.Invoke(plugin);
        return plugin;
    }

    public void InitializePlugin(Guid pluginId, IPluginContext context)
    {
        if (_pluginInstances.TryGetValue(pluginId, out var plugin))
        {
            plugin.Initialize(context);
        }
    }

    public bool Enable(Guid pluginId)
    {
        if (_pluginInstances.TryGetValue(pluginId, out var plugin))
        {
            plugin.IsEnabled = true;
            return true;
        }
        return false;
    }

    public bool Disable(Guid pluginId)
    {
        if (_pluginInstances.TryGetValue(pluginId, out var plugin))
        {
            plugin.OnDisabled();
            plugin.IsEnabled = false;
            return true;
        }
        return false;
    }

    public bool Reload(Guid pluginId, IPluginContext context)
    {
        if (!_pluginInstances.TryGetValue(pluginId, out var oldPlugin))
            return false;

        if (!_loadedPlugins.TryGetValue(pluginId, out var oldContext))
            return false;

        var assemblyPath = oldContext.AssemblyPath;
        oldPlugin.OnDisabled();
        PluginUnloaded?.Invoke(oldPlugin);
        oldPlugin.Dispose();

        _pluginInstances.TryRemove(pluginId, out _);
        _loadedPlugins.TryRemove(pluginId, out _);

        _ = Task.Run(() => oldContext.Unload());

        var newPlugin = LoadFromAssembly(assemblyPath);
        if (newPlugin != null)
        {
            newPlugin.Initialize(context);
            return true;
        }
        return false;
    }

    public void Dispose()
    {
        foreach (var kvp in _pluginInstances)
        {
            kvp.Value.Dispose();
            PluginUnloaded?.Invoke(kvp.Value);
        }
        _pluginInstances.Clear();
        _loadedPlugins.Clear();
    }

    private class PluginLoadContext
    {
        public string AssemblyPath { get; }
        private readonly AssemblyLoadContext _context;
        private IPlugin? _instance;

        public PluginLoadContext(string assemblyPath, AssemblyLoadContext context, IPlugin instance)
        {
            AssemblyPath = assemblyPath;
            _context = context;
            _instance = instance;
        }

        public IPlugin Plugin => _instance!;

        public void Unload()
        {
            _instance = null;
            _context.Unload();
        }
    }
}
