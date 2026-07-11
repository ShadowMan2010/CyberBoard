using CyberBoard.Core.Models;

namespace CyberBoard.Core.Services;

public interface IDrawingService
{
    Stroke? ActiveStroke { get; set; }
    BrushPreset? ActiveBrush { get; set; }

    void BeginStroke(double x, double y, double pressure);
    void ContinueStroke(double x, double y, double pressure);
    void EndStroke();

    void AddShape(Shape shape);
    void AddTextBlock(TextBlock textBlock);
    void AddInsertableObject(InsertableObject insertable);

    void RemoveObject(Guid objectId);
    void SelectObject(Guid objectId);
    void DeselectAll();
    void MoveObject(Guid objectId, double offsetX, double offsetY);
    void ScaleObject(Guid objectId, double scaleX, double scaleY);
    void RotateObject(Guid objectId, double angle);
    void BringToFront(Guid objectId);
    void SendToBack(Guid objectId);

    IReadOnlyList<CanvasObject> GetObjectsInRect(double x, double y, double width, double height);
    CanvasObject? HitTest(double x, double y);
}
