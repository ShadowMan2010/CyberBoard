using System;
using System.Collections.Generic;

namespace CyberBoard.Plugins;

public interface IBrushPlugin : IPlugin
{
    IReadOnlyList<string> GetBrushTypes();
    object CreateBrush(string typeName);
}
