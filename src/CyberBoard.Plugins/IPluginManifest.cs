using System;
using System.Collections.Generic;

namespace CyberBoard.Plugins;

public interface IPluginManifest
{
    string Id { get; }
    string Name { get; }
    string Version { get; }
    string Description { get; }
    string Author { get; }
    string EntryAssembly { get; }
    IReadOnlyList<string> Dependencies { get; }
}
