namespace CyberBoard.Core.Models;

public abstract class CanvasObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public double X { get; set; }
    public double Y { get; set; }
    public double Rotation { get; set; }
    public double Scale { get; set; } = 1.0;
    public bool IsSelected { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsLocked { get; set; }
    public int ZIndex { get; set; }
    public Guid? LayerId { get; set; }
    public double Opacity { get; set; } = 1.0;
    public (double X, double Y, double Width, double Height) BoundingRect { get; set; }
}
