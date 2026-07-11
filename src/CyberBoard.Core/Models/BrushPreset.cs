using CyberBoard.Core.Enums;

namespace CyberBoard.Core.Models;

public class BrushPreset
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DrawingTools ToolType { get; set; } = DrawingTools.Pen;
    public string Color { get; set; } = "#FFFFFF";
    public double Thickness { get; set; } = 2.0;
    public double Opacity { get; set; } = 1.0;
    public double MinThickness { get; set; } = 0.5;
    public double MaxThickness { get; set; } = 10.0;
    public double Smoothness { get; set; } = 0.5;
    public double VelocitySensitivity { get; set; } = 0.5;
}
