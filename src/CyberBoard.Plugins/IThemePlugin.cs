using System;
using System.Collections.Generic;

namespace CyberBoard.Plugins;

public interface IThemePlugin : IPlugin
{
    string GetThemeName();
    IReadOnlyDictionary<string, string> GetAccentColors();
    IReadOnlyDictionary<string, string> GetBackgroundColors();
    void ApplyTheme();
}
