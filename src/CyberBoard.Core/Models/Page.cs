using CyberBoard.Core.Enums;

namespace CyberBoard.Core.Models;

public class Page
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<Layer> Layers { get; set; } = [];
    public BackgroundType BackgroundType { get; set; } = BackgroundType.Blank;
    public string BackgroundColor { get; set; } = "#1A1A2E";
    public string? BackgroundImagePath { get; set; }
    public double Width { get; set; } = 1920.0;
    public double Height { get; set; } = 1080.0;
    public int OrderIndex { get; set; }
}
