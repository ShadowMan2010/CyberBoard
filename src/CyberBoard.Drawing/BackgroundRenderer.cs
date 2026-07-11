using CyberBoard.Core.Enums;
using SkiaSharp;

namespace CyberBoard.Drawing;

public class BackgroundRenderer
{
    public SKColor BackgroundColor { get; set; } = ColorHelper.DarkBg;
    public SKColor AccentColor { get; set; } = ColorHelper.NeonCyan;
    public float GridSpacing { get; set; } = 30f;
    public float DotSpacing { get; set; } = 25f;
    public string? CustomImagePath { get; set; }

    public void Render(SKCanvas canvas, SKRect bounds, BackgroundType type)
    {
        switch (type)
        {
            case BackgroundType.Blank:
                RenderBlank(canvas, bounds);
                break;
            case BackgroundType.Grid:
                RenderGrid(canvas, bounds);
                break;
            case BackgroundType.Dots:
                RenderDots(canvas, bounds);
                break;
            case BackgroundType.EngineeringPaper:
                RenderEngineeringPaper(canvas, bounds);
                break;
            case BackgroundType.GraphPaper:
                RenderGraphPaper(canvas, bounds);
                break;
            case BackgroundType.MusicSheet:
                RenderMusicSheet(canvas, bounds);
                break;
            case BackgroundType.Storyboard:
                RenderStoryboard(canvas, bounds);
                break;
            case BackgroundType.Custom:
            case BackgroundType.ImageBackground:
                RenderCustomImage(canvas, bounds);
                break;
        }
    }

    private void RenderBlank(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(BackgroundColor);
    }

    private void RenderGrid(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(BackgroundColor);

        using var paint = new SKPaint
        {
            Color = ColorHelper.GridLineDark,
            StrokeWidth = 0.5f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        float startX = MathF.Floor(bounds.Left / GridSpacing) * GridSpacing;
        float startY = MathF.Floor(bounds.Top / GridSpacing) * GridSpacing;

        for (float x = startX; x <= bounds.Right; x += GridSpacing)
            canvas.DrawLine(x, bounds.Top, x, bounds.Bottom, paint);
        for (float y = startY; y <= bounds.Bottom; y += GridSpacing)
            canvas.DrawLine(bounds.Left, y, bounds.Right, y, paint);
    }

    private void RenderDots(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(BackgroundColor);

        using var paint = new SKPaint
        {
            Color = ColorHelper.DotPatternDark,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        float startX = MathF.Floor(bounds.Left / DotSpacing) * DotSpacing;
        float startY = MathF.Floor(bounds.Top / DotSpacing) * DotSpacing;

        for (float x = startX; x <= bounds.Right; x += DotSpacing)
        {
            for (float y = startY; y <= bounds.Bottom; y += DotSpacing)
            {
                canvas.DrawCircle(x, y, 1.2f, paint);
            }
        }
    }

    private void RenderEngineeringPaper(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(new SKColor(0xF5, 0xF5, 0xF0));

        float spacing = 5f;
        float majorSpacing = 25f;

        using var minorPaint = new SKPaint
        {
            Color = new SKColor(0xA8, 0xD8, 0xB0, 100),
            StrokeWidth = 0.3f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        using var majorPaint = new SKPaint
        {
            Color = new SKColor(0x6B, 0xB8, 0x80, 160),
            StrokeWidth = 0.5f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        using var marginPaint = new SKPaint
        {
            Color = new SKColor(0xE0, 0x60, 0x60, 150),
            StrokeWidth = 1f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        float startX = MathF.Floor(bounds.Left / spacing) * spacing;
        float startY = MathF.Floor(bounds.Top / spacing) * spacing;

        for (float x = startX; x <= bounds.Right; x += spacing)
        {
            var p = MathF.Abs(x % majorSpacing) < 0.01f ? majorPaint : minorPaint;
            canvas.DrawLine(x, bounds.Top, x, bounds.Bottom, p);
        }
        for (float y = startY; y <= bounds.Bottom; y += spacing)
        {
            var p = MathF.Abs(y % majorSpacing) < 0.01f ? majorPaint : minorPaint;
            canvas.DrawLine(bounds.Left, y, bounds.Right, y, p);
        }

        float marginLeft = bounds.Left + majorSpacing * 2;
        canvas.DrawLine(marginLeft, bounds.Top, marginLeft, bounds.Bottom, marginPaint);
    }

    private void RenderGraphPaper(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(new SKColor(0xFA, 0xFA, 0xFA));

        float minorSpacing = 5f;
        float majorSpacing = 25f;

        using var minorPaint = new SKPaint
        {
            Color = new SKColor(0xC0, 0xD0, 0xE0, 80),
            StrokeWidth = 0.3f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        using var majorPaint = new SKPaint
        {
            Color = new SKColor(0x60, 0x90, 0xC0, 180),
            StrokeWidth = 0.7f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        float startX = MathF.Floor(bounds.Left / minorSpacing) * minorSpacing;
        float startY = MathF.Floor(bounds.Top / minorSpacing) * minorSpacing;

        for (float x = startX; x <= bounds.Right; x += minorSpacing)
        {
            var p = MathF.Abs(x % majorSpacing) < 0.01f ? majorPaint : minorPaint;
            canvas.DrawLine(x, bounds.Top, x, bounds.Bottom, p);
        }
        for (float y = startY; y <= bounds.Bottom; y += minorSpacing)
        {
            var p = MathF.Abs(y % majorSpacing) < 0.01f ? majorPaint : minorPaint;
            canvas.DrawLine(bounds.Left, y, bounds.Right, y, p);
        }
    }

    private void RenderMusicSheet(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(new SKColor(0xFD, 0xFD, 0xF5));

        float staffSpacing = 10f;
        float lineSpacing = 2.5f;
        float staffGroupSpacing = 60f;
        float topMargin = 40f;

        using var linePaint = new SKPaint
        {
            Color = new SKColor(0x33, 0x33, 0x33),
            StrokeWidth = 0.7f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = false
        };

        float startY = bounds.Top + topMargin;
        for (float y = startY; y < bounds.Bottom; y += staffGroupSpacing)
        {
            for (int line = 0; line < 5; line++)
            {
                float ly = y + line * lineSpacing;
                canvas.DrawLine(bounds.Left + 20, ly, bounds.Right - 20, ly, linePaint);
            }
        }
    }

    private void RenderStoryboard(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(BackgroundColor);

        int columns = 3;
        int rows = 2;
        float padding = 15f;
        float panelSpacing = 10f;

        float panelWidth = (bounds.Width - padding * 2 - (columns - 1) * panelSpacing) / columns;
        float panelHeight = (bounds.Height - padding * 2 - (rows - 1) * panelSpacing) / rows;
        float aspectRatio = 16f / 9f;

        if (panelWidth / panelHeight > aspectRatio)
            panelWidth = panelHeight * aspectRatio;
        else
            panelHeight = panelWidth / aspectRatio;

        float totalWidth = columns * panelWidth + (columns - 1) * panelSpacing;
        float totalHeight = rows * panelHeight + (rows - 1) * panelSpacing;
        float offsetX = bounds.Left + (bounds.Width - totalWidth) / 2f;
        float offsetY = bounds.Top + (bounds.Height - totalHeight) / 2f;

        using var borderPaint = new SKPaint
        {
            Color = ColorHelper.GridLineLight,
            StrokeWidth = 1f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        using var labelPaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(AccentColor, 0.5f),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        int idx = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float x = offsetX + col * (panelWidth + panelSpacing);
                float y = offsetY + row * (panelHeight + panelSpacing);
                var rect = new SKRect(x, y, x + panelWidth, y + panelHeight);

                canvas.DrawRoundRect(rect, 4f, 4f, borderPaint);

                var num = (idx + 1).ToString();
                using var textPaint = new SKPaint
                {
                    Color = ColorHelper.WithAlpha(AccentColor, 0.3f),
                    TextSize = 12f,
                    IsAntialias = true
                };
                canvas.DrawText(num, x + 6f, y + 16f, textPaint);
                idx++;
            }
        }
    }

    private void RenderCustomImage(SKCanvas canvas, SKRect bounds)
    {
        canvas.Clear(BackgroundColor);

        if (string.IsNullOrEmpty(CustomImagePath) || !File.Exists(CustomImagePath))
            return;

        try
        {
            using var bitmap = SKBitmap.Decode(CustomImagePath);
            if (bitmap != null)
            {
                using var image = SKImage.FromBitmap(bitmap);
                var src = new SKRect(0, 0, bitmap.Width, bitmap.Height);
                canvas.DrawImage(image, src, bounds);
            }
        }
        catch
        {
            RenderBlank(canvas, bounds);
        }
    }
}
