using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CyberBoard.Core.Enums;

namespace CyberBoard.UI.ViewModels;

public partial class ToolPaletteViewModel : ViewModelBase
{
    [ObservableProperty]
    private DrawingTools _selectedDrawingTool = DrawingTools.Pen;

    [ObservableProperty]
    private EraserTools _selectedEraserTool = EraserTools.PixelEraser;

    [ObservableProperty]
    private ShapeTools _selectedShapeTool = ShapeTools.Rectangle;

    [ObservableProperty]
    private SubjectTools _selectedSubjectTool = SubjectTools.None;

    [ObservableProperty]
    private UtilityTools _selectedUtilityTool = UtilityTools.SelectionTool;

    [ObservableProperty]
    private string _activeCategory = "Drawing";

    [ObservableProperty]
    private string _brushColor = "#00FFFF";

    [ObservableProperty]
    private double _brushThickness = 3.0;

    [ObservableProperty]
    private double _brushOpacity = 1.0;

    public ObservableCollection<string> DrawingToolNames { get; } =
    [
        "Pen", "Pencil", "Brush", "Marker", "Highlighter",
        "Calligraphy Pen", "Airbrush", "Neon Pen", "Glow Brush",
        "Pattern Brush", "Texture Brush", "Magic Pen", "Pixel Brush",
        "Watercolor", "Chalk", "Laser Pointer"
    ];

    public ObservableCollection<string> EraserToolNames { get; } =
    [
        "Pixel Eraser", "Stroke Eraser", "Object Eraser",
        "Partial Eraser", "Magic Eraser"
    ];

    public ObservableCollection<string> ShapeToolNames { get; } =
    [
        "Rectangle", "Rounded Rectangle", "Circle", "Ellipse",
        "Triangle", "Diamond", "Arrow", "Double Arrow",
        "Polygon", "Star", "Bezier Curve", "Spline"
    ];

    public ObservableCollection<string> SubjectToolNames { get; } =
    [
        "Ruler", "Protractor", "Compass",
        "30° Set Square", "45° Set Square",
        "Function Graph", "2D Coordinates", "3D Coordinates",
        "Formula Recognition", "Calculator",
        "Force Simulation", "Periodic Table",
        "Atomic Structure", "Beakers", "Four-Wire Grid"
    ];

    public ObservableCollection<string> UtilityToolNames { get; } =
    [
        "Magnifying Glass", "Spotlight", "Screen Cover",
        "Screen Recording", "Clock", "Calendar", "Timer",
        "Physical Booth", "Screenshot", "Panel in Panel",
        "Page Playback", "Text", "Selection", "Grab", "Hand"
    ];

    public ObservableCollection<string> RecentColors { get; } =
    [
        "#00FFFF", "#BF00FF", "#39FF14", "#FF6EC7",
        "#FFFF00", "#FF4444", "#FFFFFF", "#0088FF"
    ];

    public ObservableCollection<string> CategoryNames { get; } =
    [
        "Drawing", "Eraser", "Shape", "Subject", "Utility"
    ];
}
