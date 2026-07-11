using CyberBoard.Core.Enums;

namespace CyberBoard.Core.Services;

public interface ISettingsService
{
    SubjectMode CurrentSubjectMode { get; set; }
    ViewMode CurrentViewMode { get; set; }
    string DefaultFontFamily { get; set; }
    double DefaultFontSize { get; set; }
    bool AutoSaveEnabled { get; set; }
    int AutoSaveIntervalSeconds { get; set; }
    bool ShowGrid { get; set; }
    bool SnapToGrid { get; set; }
    double GridSize { get; set; }
    bool SmoothStrokes { get; set; }
    double PressureSensitivity { get; set; }

    T? GetSetting<T>(string key);
    void SetSetting<T>(string key, T value);
    void Save();
    void Reset();
}
