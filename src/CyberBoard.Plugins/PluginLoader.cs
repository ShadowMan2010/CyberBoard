using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;

namespace CyberBoard.Plugins;

internal class PluginLoader
{
    private readonly Dictionary<string, AssemblyLoadContext> _contexts = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Assembly> _assemblies = new(StringComparer.OrdinalIgnoreCase);

    public PluginLoadContextResult? LoadAssembly(string assemblyPath)
    {
        if (string.IsNullOrEmpty(assemblyPath) || !File.Exists(assemblyPath))
            return null;

        if (_contexts.TryGetValue(assemblyPath, out _))
            return null;

        var context = new CustomAssemblyLoadContext(assemblyPath);
        var assembly = context.LoadFromAssemblyPath(assemblyPath);
        var pluginTypes = assembly.GetTypes().Where(t => !t.IsAbstract && !t.IsInterface && t.IsPublic && typeof(IPlugin).IsAssignableFrom(t)).ToList();

        if (pluginTypes.Count == 0)
        {
            context.Unload();
            return null;
        }

        var targetCtor = pluginTypes
            .SelectMany(t => t.GetConstructors())
            .FirstOrDefault(c => c.GetParameters().Length == 0);

        if (targetCtor == null)
        {
            context.Unload();
            return null;
        }

        var instance = (IPlugin)targetCtor.Invoke(null);

        _contexts[assemblyPath] = context;
        _assemblies[assemblyPath] = assembly;

        return new PluginLoadContextResult(assemblyPath, assembly, context, instance);
    }

    public class PluginLoadContextResult
    {
        public string AssemblyPath { get; }
        public Assembly Assembly { get; }
        public CustomAssemblyLoadContext Context { get; }
        public IPlugin Plugin { get; }

        public PluginLoadContextResult(string assemblyPath, Assembly assembly, CustomAssemblyLoadContext context, IPlugin plugin)
        {
            AssemblyPath = assemblyPath;
            Assembly = assembly;
            Context = context;
            Plugin = plugin;
        }
    }
}

internal class CustomAssemblyLoadContext : AssemblyLoadContext
{
    private readonly string _assemblyPath;
    private readonly string _directory;
    private readonly AssemblyDependencyResolver _resolver;

    public CustomAssemblyLoadContext(string assemblyPath) : base(isCollectible: true)
    {
        _assemblyPath = assemblyPath;
        _directory = Path.GetDirectoryName(assemblyPath) ?? ".";
        _resolver = new AssemblyDependencyResolver(assemblyPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var resolved = _resolver.ResolveAssemblyToPath(assemblyName);
        if (!string.IsNullOrEmpty(resolved) && File.Exists(resolved))
        {
            return LoadFromAssemblyPath(resolved);
        }

        var runtimePath = Path.Combine(_directory, assemblyName.Name + ".dll");
        if (File.Exists(runtimePath))
            return LoadFromAssemblyPath(runtimePath);

        return null;
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        if (!string.IsNullOrEmpty(path))
            return LoadUnmanagedDllFromPath(path);
        return base.LoadUnmanagedDll(unmanagedDllName);
    }
}
