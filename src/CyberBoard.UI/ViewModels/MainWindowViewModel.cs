using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CyberBoard.Core.Enums;

namespace CyberBoard.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private DrawingTools _currentDrawingTool = DrawingTools.Pen;

    [ObservableProperty]
    private EraserTools _currentEraserTool = EraserTools.PixelEraser;

    [ObservableProperty]
    private ShapeTools _currentShapeTool = ShapeTools.Rectangle;

    [ObservableProperty]
    private SubjectTools _currentSubjectTool = SubjectTools.None;

    [ObservableProperty]
    private UtilityTools _currentUtilityTool = UtilityTools.SelectionTool;

    [ObservableProperty]
    private SubjectMode _subjectMode = SubjectMode.General;

    [ObservableProperty]
    private ViewMode _viewMode = ViewMode.Standard;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageDisplayText))]
    private double _zoomLevel = 100.0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageDisplayText))]
    private int _currentPageIndex;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentToolName))]
    private string _toolCategory = "Drawing";

    [ObservableProperty]
    private bool _isLeftSidebarVisible = true;

    [ObservableProperty]
    private bool _isRightSidebarVisible = true;

    [ObservableProperty]
    private bool _isUpdateAvailable;

    [ObservableProperty]
    private double _cursorX;

    [ObservableProperty]
    private double _cursorY;

    public ObservableCollection<PageViewModel> Pages { get; } = [];
    public ObservableCollection<LayerViewModel> Layers { get; } = [];
    public ObservableCollection<string> UndoStack { get; } = [];
    public ObservableCollection<string> RedoStack { get; } = [];

    public string CurrentToolName => ToolCategory switch
    {
        "Drawing" => CurrentDrawingTool.ToString(),
        "Eraser" => CurrentEraserTool.ToString(),
        "Shape" => CurrentShapeTool.ToString(),
        "Subject" => CurrentSubjectTool.ToString(),
        "Utility" => CurrentUtilityTool.ToString(),
        _ => "Select"
    };

    public string PageDisplayText => Pages.Count > 0
        ? $"Page {CurrentPageIndex + 1} / {Pages.Count}"
        : "No Pages";

    [RelayCommand]
    private void NewProject()
    {
        Pages.Clear();
        Layers.Clear();
        AddPage();
    }

    [RelayCommand]
    private void AddPage()
    {
        var page = new PageViewModel
        {
            Name = $"Page {Pages.Count + 1}",
            PageIndex = Pages.Count
        };
        Pages.Add(page);
        CurrentPageIndex = Pages.Count - 1;
    }

    [RelayCommand]
    private void DeletePage()
    {
        if (Pages.Count <= 1) return;
        var idx = CurrentPageIndex;
        Pages.RemoveAt(idx);
        for (int i = 0; i < Pages.Count; i++)
            Pages[i].PageIndex = i;
        CurrentPageIndex = Math.Min(idx, Pages.Count - 1);
    }

    [RelayCommand]
    private void PreviousPage()
    {
        if (CurrentPageIndex > 0)
            CurrentPageIndex--;
    }

    [RelayCommand]
    private void NextPage()
    {
        if (CurrentPageIndex < Pages.Count - 1)
            CurrentPageIndex++;
    }

    [RelayCommand]
    private void ToggleLeftSidebar() => IsLeftSidebarVisible = !IsLeftSidebarVisible;

    [RelayCommand]
    private void ToggleRightSidebar() => IsRightSidebarVisible = !IsRightSidebarVisible;

    [RelayCommand]
    private void ZoomIn() => ZoomLevel = Math.Min(ZoomLevel + 10, 500);

    [RelayCommand]
    private void ZoomOut() => ZoomLevel = Math.Max(ZoomLevel - 10, 10);

    [RelayCommand]
    private void ZoomReset() => ZoomLevel = 100;

    [RelayCommand]
    private void Undo()
    {
        if (UndoStack.Count > 0)
        {
            var action = UndoStack[^1];
            UndoStack.RemoveAt(UndoStack.Count - 1);
            RedoStack.Add(action);
        }
    }

    [RelayCommand]
    private void Redo()
    {
        if (RedoStack.Count > 0)
        {
            var action = RedoStack[^1];
            RedoStack.RemoveAt(RedoStack.Count - 1);
            UndoStack.Add(action);
        }
    }

    [RelayCommand]
    private void Save() { }

    [RelayCommand]
    private void OpenProject() { }

    [RelayCommand]
    private void CheckForUpdate() => IsUpdateAvailable = true;
}
