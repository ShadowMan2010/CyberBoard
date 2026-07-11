namespace CyberBoard.Core.Services;

public interface IThemeService
{
    string PrimaryColor { get; set; }
    string SecondaryColor { get; set; }
    string AccentColor { get; set; }
    string BackgroundColor { get; set; }
    string SurfaceColor { get; set; }
    string TextColor { get; set; }
    bool IsNeonGlowEnabled { get; set; }
    double NeonGlowIntensity { get; set; }
    bool IsCyberGridEnabled { get; set; }
    string AccentGradientStart { get; set; }
    string AccentGradientEnd { get; set; }

    void ApplyCyberpunkTheme();
    void ApplyMinimalTheme();
    void ApplyCustomTheme(string themePath);
    IReadOnlyList<string> GetAvailableThemes();
}
