namespace CyberBoard.Core.Enums;

[Flags]
public enum DrawingTools
{
    None = 0,
    Pen = 1 << 0,
    Pencil = 1 << 1,
    Brush = 1 << 2,
    Marker = 1 << 3,
    Highlighter = 1 << 4,
    CalligraphyPen = 1 << 5,
    Airbrush = 1 << 6,
    NeonPen = 1 << 7,
    GlowBrush = 1 << 8,
    PatternBrush = 1 << 9,
    TextureBrush = 1 << 10,
    MagicPen = 1 << 11,
    PixelBrush = 1 << 12,
    Watercolor = 1 << 13,
    Chalk = 1 << 14,
    LaserPointer = 1 << 15
}

[Flags]
public enum EraserTools
{
    None = 0,
    PixelEraser = 1 << 0,
    StrokeEraser = 1 << 1,
    ObjectEraser = 1 << 2,
    PartialEraser = 1 << 3,
    MagicEraser = 1 << 4
}

[Flags]
public enum ShapeTools
{
    None = 0,
    Rectangle = 1 << 0,
    RoundedRectangle = 1 << 1,
    Circle = 1 << 2,
    Ellipse = 1 << 3,
    Triangle = 1 << 4,
    Diamond = 1 << 5,
    Arrow = 1 << 6,
    DoubleArrow = 1 << 7,
    Polygon = 1 << 8,
    Star = 1 << 9,
    BezierCurve = 1 << 10,
    Spline = 1 << 11
}

[Flags]
public enum SubjectTools
{
    None = 0,
    Ruler = 1 << 0,
    Protractor = 1 << 1,
    Compass = 1 << 2,
    SetSquare30 = 1 << 3,
    SetSquare45 = 1 << 4,
    MathFunctionGraph = 1 << 5,
    MathCoordinateSystem2D = 1 << 6,
    MathCoordinateSystem3D = 1 << 7,
    MathFormulaRecognition = 1 << 8,
    Calculator = 1 << 9,
    PhysicsForceSimulation = 1 << 10,
    ChemistryPeriodicTable = 1 << 11,
    ChemistryAtomicStructure = 1 << 12,
    ChemistryBeakers = 1 << 13,
    EnglishFourWireGrid = 1 << 14
}

[Flags]
public enum UtilityTools
{
    None = 0,
    MagnifyingGlass = 1 << 0,
    Spotlight = 1 << 1,
    ScreenCover = 1 << 2,
    ScreenRecording = 1 << 3,
    Clock = 1 << 4,
    Calendar = 1 << 5,
    Timer = 1 << 6,
    PhysicalBooth = 1 << 7,
    Screenshot = 1 << 8,
    PanelInPanel = 1 << 9,
    PagePlayback = 1 << 10,
    TextTool = 1 << 11,
    SelectionTool = 1 << 12,
    GrabTool = 1 << 13,
    HandTool = 1 << 14
}

public enum CursorTool
{
    Default,
    Move,
    Resize,
    Rotate,
    Text,
    Crosshair
}

public enum BrowserTool
{
    None,
    Internal,
    Embedded
}

public enum ResourcePoolTool
{
    None,
    LocalAssets,
    OnlineLibrary,
    SharedResources
}
