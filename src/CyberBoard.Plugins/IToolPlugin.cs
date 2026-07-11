using System;
using System.Threading.Tasks;

namespace CyberBoard.Plugins;

public interface IToolPlugin : IPlugin
{
    object GetToolInfo();
    object CreateTool();
    Task ExecuteAsync(object tool, object data);
}
