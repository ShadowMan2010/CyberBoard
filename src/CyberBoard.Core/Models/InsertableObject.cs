namespace CyberBoard.Core.Models;

public enum InsertableObjectType
{
    Image,
    Pdf,
    Audio,
    Video
}

public class InsertableObject : CanvasObject
{
    public string FilePath { get; set; } = string.Empty;
    public InsertableObjectType ObjectType { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}
