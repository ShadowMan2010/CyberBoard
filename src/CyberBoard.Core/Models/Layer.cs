using CyberBoard.Core.Enums;

namespace CyberBoard.Core.Models;

public class Layer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public List<CanvasObject> Objects { get; set; } = [];
    public bool IsVisible { get; set; } = true;
    public bool IsLocked { get; set; }
    public double Opacity { get; set; } = 1.0;
    public BlendMode BlendMode { get; set; } = BlendMode.Normal;
    public Guid? ParentFolderId { get; set; }
}
