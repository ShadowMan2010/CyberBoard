using SkiaSharp;

namespace CyberBoard.Drawing;

public static class ColorHelper
{
    public static readonly SKColor NeonCyan = SKColor.Parse("#00FFFF");
    public static readonly SKColor NeonPurple = SKColor.Parse("#BF00FF");
    public static readonly SKColor NeonGreen = SKColor.Parse("#39FF14");
    public static readonly SKColor NeonPink = SKColor.Parse("#FF6EC7");
    public static readonly SKColor DarkBg = SKColor.Parse("#0A0A0F");
    public static readonly SKColor PanelBg = SKColor.Parse("#12121A");

    public static readonly SKColor NeonYellow = SKColor.Parse("#FFF01F");
    public static readonly SKColor NeonOrange = SKColor.Parse("#FF9100");
    public static readonly SKColor NeonRed = SKColor.Parse("#FF073A");
    public static readonly SKColor NeonBlue = SKColor.Parse("#04D9FF");

    public static readonly SKColor GridLineDark = SKColor.Parse("#1A1A2E");
    public static readonly SKColor GridLineLight = SKColor.Parse("#2A2A3E");
    public static readonly SKColor DotPatternDark = SKColor.Parse("#252535");
    public static readonly SKColor SelectionBox = new SKColor(0x00, 0xFF, 0xFF, 180);
    public static readonly SKColor HandleFill = SKColor.Parse("#00FFFF");
    public static readonly SKColor HandleStroke = SKColor.Parse("#0A0A0F");
    public static readonly SKColor SpotlightEdge = new SKColor(0xBF, 0x00, 0xFF, 100);

    public static SKColor WithAlpha(SKColor color, byte alpha)
    {
        return new SKColor(color.Red, color.Green, color.Blue, alpha);
    }

    public static SKColor WithAlpha(SKColor color, float alpha)
    {
        return new SKColor(color.Red, color.Green, color.Blue, (byte)(alpha * 255f));
    }

    public static SKColor Lerp(SKColor a, SKColor b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return new SKColor(
            (byte)(a.Red + (b.Red - a.Red) * t),
            (byte)(a.Green + (b.Green - a.Green) * t),
            (byte)(a.Blue + (b.Blue - a.Blue) * t),
            (byte)(a.Alpha + (b.Alpha - a.Alpha) * t));
    }

    public static SKColor Brighten(SKColor color, float amount)
    {
        float r = Math.Min(255f, color.Red + 255f * amount);
        float g = Math.Min(255f, color.Green + 255f * amount);
        float b = Math.Min(255f, color.Blue + 255f * amount);
        return new SKColor((byte)r, (byte)g, (byte)b, color.Alpha);
    }

    public static SKColor Darken(SKColor color, float amount)
    {
        float r = Math.Max(0f, color.Red - 255f * amount);
        float g = Math.Max(0f, color.Green - 255f * amount);
        float b = Math.Max(0f, color.Blue - 255f * amount);
        return new SKColor((byte)r, (byte)g, (byte)b, color.Alpha);
    }

    public static SKColor FromHsv(float hue, float saturation, float value, byte alpha = 255)
    {
        float c = value * saturation;
        float x = c * (1f - MathF.Abs(hue / 60f % 2f - 1f));
        float m = value - c;
        float r, g, b;
        if (hue < 60f) { r = c; g = x; b = 0; }
        else if (hue < 120f) { r = x; g = c; b = 0; }
        else if (hue < 180f) { r = 0; g = c; b = x; }
        else if (hue < 240f) { r = 0; g = x; b = c; }
        else if (hue < 300f) { r = x; g = 0; b = c; }
        else { r = c; g = 0; b = x; }
        return new SKColor(
            (byte)((r + m) * 255f),
            (byte)((g + m) * 255f),
            (byte)((b + m) * 255f),
            alpha);
    }

    public static (float Hue, float Saturation, float Value) ToHsv(SKColor color)
    {
        float r = color.Red / 255f;
        float g = color.Green / 255f;
        float b = color.Blue / 255f;
        float max = MathF.Max(r, MathF.Max(g, b));
        float min = MathF.Min(r, MathF.Min(g, b));
        float d = max - min;
        float h = 0f;
        float s = max == 0f ? 0f : d / max;
        float v = max;
        if (d != 0f)
        {
            if (max == r) h = 60f * ((g - b) / d % 6f);
            else if (max == g) h = 60f * ((b - r) / d + 2f);
            else h = 60f * ((r - g) / d + 4f);
            if (h < 0f) h += 360f;
        }
        return (h, s, v);
    }

    public static SKColor ParseHex(string hex)
    {
        return SKColor.Parse(hex);
    }

    public static string ToHex(SKColor color)
    {
        return $"#{color.Red:X2}{color.Green:X2}{color.Blue:X2}";
    }

    public static string ToHexWithAlpha(SKColor color)
    {
        return $"#{color.Red:X2}{color.Green:X2}{color.Blue:X2}{color.Alpha:X2}";
    }

    public static SKColor NeonGlow(SKColor baseColor, float intensity)
    {
        byte a = (byte)Math.Min(255, baseColor.Alpha * intensity);
        return new SKColor(baseColor.Red, baseColor.Green, baseColor.Blue, a);
    }

    public static SKPaint CreateGlowPaint(SKColor color, float strokeWidth, float glowRadius)
    {
        var paint = new SKPaint
        {
            Color = WithAlpha(color, 0.3f),
            StrokeWidth = strokeWidth + glowRadius * 2f,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, glowRadius)
        };
        return paint;
    }

    public static SKPaint CreateNeonPaint(SKColor color, float strokeWidth)
    {
        var paint = new SKPaint
        {
            Color = color,
            StrokeWidth = strokeWidth,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true
        };
        return paint;
    }

    public static SKColor CyberpunkPalette(int index)
    {
        SKColor[] palette = [NeonCyan, NeonPurple, NeonGreen, NeonPink, NeonYellow, NeonOrange, NeonRed, NeonBlue];
        return palette[index % palette.Length];
    }
}
