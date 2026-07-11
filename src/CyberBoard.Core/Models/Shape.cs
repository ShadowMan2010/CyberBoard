using CyberBoard.Core.Enums;

namespace CyberBoard.Core.Models;

public class Shape : CanvasObject
{
    public ShapeTools ShapeType { get; set; }
    public List<StylusPoint> Points { get; set; } = [];
    public Stroke? Stroke { get; set; }
    public string? FillColor { get; set; }
    public Dictionary<string, object> Properties { get; set; } = [];
}
