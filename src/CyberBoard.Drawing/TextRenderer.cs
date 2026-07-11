using SkiaSharp;

namespace CyberBoard.Drawing;

public class TextRenderer
{
    public void Render(SKCanvas canvas, string text, SKPoint position, TextRenderOptions options)
    {
        if (string.IsNullOrEmpty(text)) return;

        using var font = CreateFont(options);
        using var paint = CreatePaint(options);

        var lines = text.Split('\n');
        float y = position.Y;

        foreach (var line in lines)
        {
            switch (options.Alignment)
            {
                case TextAlignment.Left:
                    canvas.DrawText(line, position.X, y, font, paint);
                    break;
                case TextAlignment.Center:
                    paint.TextAlign = SKTextAlign.Center;
                    canvas.DrawText(line, position.X, y, font, paint);
                    break;
                case TextAlignment.Right:
                    paint.TextAlign = SKTextAlign.Right;
                    canvas.DrawText(line, position.X, y, font, paint);
                    break;
            }
            y += options.FontSize * options.LineHeight;
        }
    }

    public void Render(SKCanvas canvas, string text, SKRect bounds, TextRenderOptions options)
    {
        if (string.IsNullOrEmpty(text)) return;

        using var font = CreateFont(options);
        using var paint = CreatePaint(options);

        var lines = text.Split('\n');
        float y = bounds.Top + options.FontSize;

        foreach (var line in lines)
        {
            if (y > bounds.Bottom) break;

            float x;
            switch (options.Alignment)
            {
                case TextAlignment.Left:
                    x = bounds.Left + 4f;
                    paint.TextAlign = SKTextAlign.Left;
                    break;
                case TextAlignment.Center:
                    x = bounds.MidX;
                    paint.TextAlign = SKTextAlign.Center;
                    break;
                case TextAlignment.Right:
                    x = bounds.Right - 4f;
                    paint.TextAlign = SKTextAlign.Right;
                    break;
                default:
                    x = bounds.Left + 4f;
                    break;
            }

            float lineWidth = font.MeasureText(line);
            if (lineWidth > bounds.Width - 8f)
            {
                RenderWrappedText(canvas, line, bounds, y, font, paint, options);
            }
            else
            {
                canvas.DrawText(line, x, y, font, paint);
            }
            y += options.FontSize * options.LineHeight;
        }
    }

    public SKRect MeasureText(string text, TextRenderOptions options)
    {
        using var font = CreateFont(options);
        using var paint = CreatePaint(options);
        float width = font.MeasureText(text, paint);
        float height = font.Size;
        int lineCount = text.Split('\n').Length;
        return new SKRect(0, 0, width, height * lineCount * options.LineHeight);
    }

    public SKRect MeasureTextInBounds(string text, SKRect bounds, TextRenderOptions options)
    {
        using var font = CreateFont(options);
        using var paint = CreatePaint(options);

        float totalHeight = 0f;
        float maxWidth = 0f;
        var lines = text.Split('\n');

        foreach (var line in lines)
        {
            float lineWidth = font.MeasureText(line, paint);
            if (lineWidth > bounds.Width - 8f)
            {
                var wrapped = WrapText(line, font, bounds.Width - 8f);
                foreach (var wLine in wrapped)
                {
                    float wWidth = font.MeasureText(wLine, paint);
                    if (wWidth > maxWidth) maxWidth = wWidth;
                    totalHeight += options.FontSize * options.LineHeight;
                }
            }
            else
            {
                if (lineWidth > maxWidth) maxWidth = lineWidth;
                totalHeight += options.FontSize * options.LineHeight;
            }
        }

        return new SKRect(0, 0, maxWidth, totalHeight);
    }

    public void RenderWithBackground(SKCanvas canvas, string text, SKRect bounds, TextRenderOptions options)
    {
        if (options.ShowBackground)
        {
            using var bgPaint = new SKPaint
            {
                Color = ColorHelper.WithAlpha(options.BackgroundColor, options.BackgroundAlpha),
                Style = SKPaintStyle.Fill,
                IsAntialias = true
            };
            canvas.DrawRoundRect(bounds, 4f, 4f, bgPaint);
        }

        if (options.ShowBorder)
        {
            using var borderPaint = new SKPaint
            {
                Color = options.BorderColor,
                StrokeWidth = options.BorderWidth,
                Style = SKPaintStyle.Stroke,
                IsAntialias = true
            };
            canvas.DrawRoundRect(bounds, 4f, 4f, borderPaint);
        }

        Render(canvas, text, bounds, options);
    }

    public void RenderEditable(SKCanvas canvas, string text, SKRect bounds, TextRenderOptions options, int cursorPosition, bool showCursor, float cursorBlinkPhase)
    {
        Render(canvas, text, bounds, options);

        if (showCursor && cursorPosition >= 0 && cursorPosition <= text.Length)
        {
            using var font = CreateFont(options);
            using var paint = CreatePaint(options);

            string beforeCursor = cursorPosition > 0 ? text[..cursorPosition] : "";
            float cursorX = bounds.Left + 4f + font.MeasureText(beforeCursor, paint);

            float cursorY = bounds.Top + options.FontSize;
            string textBeforeCursor = text[..Math.Min(cursorPosition, text.Length)];
            var lines = textBeforeCursor.Split('\n');
            if (lines.Length > 0)
                cursorY = bounds.Top + options.FontSize * lines.Length * options.LineHeight;

            byte cursorAlpha = (byte)(MathF.Abs(MathF.Sin(cursorBlinkPhase * MathF.PI * 2f)) * 200);
            using var cursorPaint = new SKPaint
            {
                Color = ColorHelper.WithAlpha(ColorHelper.NeonCyan, cursorAlpha),
                StrokeWidth = 1.5f,
                Style = SKPaintStyle.Stroke,
                IsAntialias = true
            };

            canvas.DrawLine(cursorX, cursorY - options.FontSize, cursorX, cursorY + 2f, cursorPaint);
        }
    }

    private string[] WrapText(string text, SKFont font, float maxWidth)
    {
        var words = text.Split(' ');
        var lines = new List<string>();
        var currentLine = "";

        foreach (var word in words)
        {
            string testLine = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
            float width = font.MeasureText(testLine);
            if (width > maxWidth && !string.IsNullOrEmpty(currentLine))
            {
                lines.Add(currentLine);
                currentLine = word;
            }
            else
            {
                currentLine = testLine;
            }
        }
        if (!string.IsNullOrEmpty(currentLine))
            lines.Add(currentLine);
        return lines.ToArray();
    }

    private void RenderWrappedText(SKCanvas canvas, string text, SKRect bounds, float startY, SKFont font, SKPaint paint, TextRenderOptions options)
    {
        var lines = WrapText(text, font, bounds.Width - 8f);
        float y = startY;
        foreach (var line in lines)
        {
            if (y > bounds.Bottom) break;
            float x = options.Alignment switch
            {
                TextAlignment.Center => bounds.MidX,
                TextAlignment.Right => bounds.Right - 4f,
                _ => bounds.Left + 4f
            };
            paint.TextAlign = options.Alignment switch
            {
                TextAlignment.Center => SKTextAlign.Center,
                TextAlignment.Right => SKTextAlign.Right,
                _ => SKTextAlign.Left
            };
            canvas.DrawText(line, x, y, font, paint);
            y += options.FontSize * options.LineHeight;
        }
    }

    private SKFont CreateFont(TextRenderOptions options)
    {
        var typeface = !string.IsNullOrEmpty(options.FontFamily)
            ? SKTypeface.FromFamilyName(options.FontFamily, options.FontWeight switch
            {
                FontWeight.Thin => SKFontStyleWeight.Thin,
                FontWeight.Light => SKFontStyleWeight.Light,
                FontWeight.Normal => SKFontStyleWeight.Normal,
                FontWeight.Medium => SKFontStyleWeight.Medium,
                FontWeight.Bold => SKFontStyleWeight.Bold,
                FontWeight.Black => SKFontStyleWeight.Black,
                _ => SKFontStyleWeight.Normal
            }, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
            : null;

        return new SKFont(typeface, options.FontSize)
        {
            Edging = SKFontEdging.Antialias,
            Embolden = options.Bold
        };
    }

    private SKPaint CreatePaint(TextRenderOptions options)
    {
        return new SKPaint
        {
            Color = options.TextColor,
            IsAntialias = true,
            Style = SKPaintStyle.Fill,
            TextAlign = options.Alignment switch
            {
                TextAlignment.Center => SKTextAlign.Center,
                TextAlignment.Right => SKTextAlign.Right,
                _ => SKTextAlign.Left
            }
        };
    }
}

public class TextRenderOptions
{
    public float FontSize { get; set; } = 16f;
    public string? FontFamily { get; set; }
    public SKColor TextColor { get; set; } = SKColors.White;
    public TextAlignment Alignment { get; set; } = TextAlignment.Left;
    public float LineHeight { get; set; } = 1.4f;
    public bool Bold { get; set; }
    public bool Italic { get; set; }
    public FontWeight FontWeight { get; set; } = FontWeight.Normal;
    public bool ShowBackground { get; set; }
    public SKColor BackgroundColor { get; set; } = ColorHelper.PanelBg;
    public float BackgroundAlpha { get; set; } = 0.8f;
    public bool ShowBorder { get; set; }
    public SKColor BorderColor { get; set; } = ColorHelper.GridLineLight;
    public float BorderWidth { get; set; } = 1f;
}

public enum TextAlignment
{
    Left,
    Center,
    Right
}

public enum FontWeight
{
    Thin,
    Light,
    Normal,
    Medium,
    Bold,
    Black
}
