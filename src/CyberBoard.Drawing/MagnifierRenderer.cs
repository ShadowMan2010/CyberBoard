using SkiaSharp;

namespace CyberBoard.Drawing;

public class MagnifierRenderer
{
    public float MagnificationLevel { get; set; } = 2f;
    public float LensRadius { get; set; } = 100f;
    public SKColor BorderColor { get; set; } = ColorHelper.NeonCyan;
    public float BorderWidth { get; set; } = 2f;
    public SKColor HandleColor { get; set; } = ColorHelper.NeonPurple;
    public float HandleLength { get; set; } = 30f;

    public void Render(SKCanvas canvas, SKPoint lensCenter, SKSurface sourceSurface, SKRect viewport)
    {
        RenderCircleLens(canvas, lensCenter, sourceSurface, viewport);
    }

    public void RenderCircleLens(SKCanvas canvas, SKPoint center, SKSurface sourceSurface, SKRect viewport)
    {
        canvas.Save();

        var lensBounds = new SKRect(
            center.X - LensRadius,
            center.Y - LensRadius,
            center.X + LensRadius,
            center.Y + LensRadius);

        using var clipPath = new SKPath();
        clipPath.AddCircle(center.X, center.Y, LensRadius);
        canvas.ClipPath(clipPath);

        float scale = MagnificationLevel;
        float offsetX = center.X - center.X * scale;
        float offsetY = center.Y - center.Y * scale;

        canvas.Translate(offsetX, offsetY);
        canvas.Scale(scale, scale);

        using var image = sourceSurface.Snapshot();
        if (image != null)
        {
            var srcRect = new SKRect(
                center.X - LensRadius / scale,
                center.Y - LensRadius / scale,
                center.X + LensRadius / scale,
                center.Y + LensRadius / scale);
            canvas.DrawImage(image, srcRect, srcRect);
        }

        canvas.Restore();

        RenderCircleBorder(canvas, center);
    }

    public void RenderRectLens(SKCanvas canvas, SKRect lensBounds, SKSurface sourceSurface, SKRect viewport)
    {
        canvas.Save();

        using var clipPath = new SKPath();
        clipPath.AddRoundRect(lensBounds, 8f, 8f);
        canvas.ClipPath(clipPath);

        float scale = MagnificationLevel;
        float cx = lensBounds.MidX;
        float cy = lensBounds.MidY;
        float offsetX = cx - cx * scale;
        float offsetY = cy - cy * scale;

        canvas.Translate(offsetX, offsetY);
        canvas.Scale(scale, scale);

        using var image = sourceSurface.Snapshot();
        if (image != null)
        {
            var srcRect = new SKRect(
                cx - lensBounds.Width / 2f / scale,
                cy - lensBounds.Height / 2f / scale,
                cx + lensBounds.Width / 2f / scale,
                cy + lensBounds.Height / 2f / scale);
            canvas.DrawImage(image, srcRect, srcRect);
        }

        canvas.Restore();

        RenderRectBorder(canvas, lensBounds);
    }

    public void RenderWithHandle(SKCanvas canvas, SKPoint lensCenter, SKSurface sourceSurface, SKRect viewport)
    {
        RenderCircleLens(canvas, lensCenter, sourceSurface, viewport);

        var handleEnd = new SKPoint(
            lensCenter.X + HandleLength * 0.7f,
            lensCenter.Y + HandleLength * 0.7f);

        using var handlePaint = new SKPaint
        {
            Color = HandleColor,
            StrokeWidth = 4f,
            StrokeCap = SKStrokeCap.Round,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawLine(lensCenter.X, lensCenter.Y, handleEnd.X, handleEnd.Y, handlePaint);

        using var knobPaint = new SKPaint
        {
            Color = HandleColor,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawCircle(handleEnd.X, handleEnd.Y, 5f, knobPaint);
    }

    private void RenderCircleBorder(SKCanvas canvas, SKPoint center)
    {
        using var borderPaint = new SKPaint
        {
            Color = BorderColor,
            StrokeWidth = BorderWidth,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawCircle(center.X, center.Y, LensRadius, borderPaint);

        using var highlightPaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(ColorHelper.NeonCyan, 0.2f),
            StrokeWidth = 1f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 4f)
        };
        canvas.DrawCircle(center.X, center.Y, LensRadius, highlightPaint);
    }

    private void RenderRectBorder(SKCanvas canvas, SKRect bounds)
    {
        using var borderPaint = new SKPaint
        {
            Color = BorderColor,
            StrokeWidth = BorderWidth,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawRoundRect(bounds, 8f, 8f, borderPaint);
    }

    public SKPoint ScreenToLens(SKPoint screenPoint, SKPoint lensCenter)
    {
        float dx = (screenPoint.X - lensCenter.X) / MagnificationLevel + lensCenter.X;
        float dy = (screenPoint.Y - lensCenter.Y) / MagnificationLevel + lensCenter.Y;
        return new SKPoint(dx, dy);
    }

    public SKPoint LensToScreen(SKPoint lensPoint, SKPoint lensCenter)
    {
        float dx = (lensPoint.X - lensCenter.X) * MagnificationLevel + lensCenter.X;
        float dy = (lensPoint.Y - lensCenter.Y) * MagnificationLevel + lensCenter.Y;
        return new SKPoint(dx, dy);
    }
}
