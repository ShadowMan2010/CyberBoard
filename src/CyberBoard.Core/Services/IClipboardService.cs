using CyberBoard.Core.Models;

namespace CyberBoard.Core.Services;

public interface IClipboardService
{
    void CopyObjects(IReadOnlyList<CanvasObject> objects);
    void PasteObjects(double offsetX = 20, double offsetY = 20);
    void CutObjects(IReadOnlyList<CanvasObject> objects);
    bool CanPaste { get; }
    void Clear();
}
