using System;
using System.Numerics;

namespace CyberBoard.Plugins;

public interface IWidgetPlugin : IPlugin
{
    object CreateWidget();
    Vector2 GetWidgetPosition();
    void SetWidgetPosition(Vector2 position);
}
