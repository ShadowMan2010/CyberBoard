namespace CyberBoard.Core.Models;

public class TextBlock : CanvasObject
{
    public string Text { get; set; } = string.Empty;
    public string FontFamily { get; set; } = "Segoe UI";
    public double FontSize { get; set; } = 14.0;
    public string Color { get; set; } = "#FFFFFF";
    public bool IsBold { get; set; }
    public bool IsItalic { get; set; }
    public bool IsUnderline { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public bool IsHandwriting { get; set; }
}
