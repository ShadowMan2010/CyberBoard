using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace CyberBoard.Plugins;

public interface IExporterPlugin : IPlugin
{
    IReadOnlyList<string> SupportedFormats { get; }
    Task ExportAsync(Stream stream, object pageData, object options);
}
