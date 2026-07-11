using SkiaSharp;

namespace CyberBoard.Drawing;

public class SpotlightRenderer
{
    public SKColor SpotlightColor { get; set; } = ColorHelper.DarkBg;
    public float SpotlightOpacity { get; set; } = 0.7f;
    public float EdgeSoftness { get; set; } = 30f;
    public SKColor EdgeGlowColor { get; set; } = ColorHelper.SpotlightEdge;

    public void RenderCircle(SKCanvas canvas, SKRect viewport, SKPoint center, float radius)
    {
        using var veilPaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(SpotlightColor, SpotlightOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        using var path = new SKPath();
        path.AddRect(viewport);
        using var circlePath = new SKPath();
        circlePath.AddCircle(center.X, center.Y, radius);
        path.Op(circlePath, SKPathOp.Difference);

        canvas.DrawPath(path, veilPaint);

        using var glowPaint = new SKPaint
        {
            Color = EdgeGlowColor,
            StrokeWidth = 2f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, EdgeSoftness)
        };
        canvas.DrawCircle(center.X, center.Y, radius, glowPaint);

        using var edgePaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(ColorHelper.NeonCyan, 0.4f),
            StrokeWidth = 1f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawCircle(center.X, center.Y, radius, edgePaint);
    }

    public void RenderRect(SKCanvas canvas, SKRect viewport, SKRect spotlightRect)
    {
        using var veilPaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(SpotlightColor, SpotlightOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        using var path = new SKPath();
        path.AddRect(viewport);
        using var rectPath = new SKPath();
        rectPath.AddRoundRect(spotlightRect, 8f, 8f);
        path.Op(rectPath, SKPathOp.Difference);

        canvas.DrawPath(path, veilPaint);

        using var glowPaint = new SKPaint
        {
            Color = EdgeGlowColor,
            StrokeWidth = 2f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, EdgeSoftness)
        };
        canvas.DrawRoundRect(spotlightRect, 8f, 8f, glowPaint);

        using var edgePaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(ColorHelper.NeonCyan, 0.4f),
            StrokeWidth = 1f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawRoundRect(spotlightRect, 8f, 8f, edgePaint);
    }

    public void RenderOval(SKCanvas canvas, SKRect viewport, SKPoint center, float rx, float ry)
    {
        using var veilPaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(SpotlightColor, SpotlightOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        var ovalRect = new SKRect(center.X - rx, center.Y - ry, center.X + rx, center.Y + ry);

        using var path = new SKPath();
        path.AddRect(viewport);
        using var ovalPath = new SKPath();
        ovalPath.AddOval(ovalRect);
        path.Op(ovalPath, SKPathOp.Difference);

        canvas.DrawPath(path, veilPaint);

        using var glowPaint = new SKPaint
        {
            Color = EdgeGlowColor,
            StrokeWidth = 2f,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, EdgeSoftness)
        };
        canvas.DrawOval(ovalRect, glowPaint);
    }
}
