using SkiaSharp;

namespace CyberBoard.Drawing;

public class ScreenCoverRenderer
{
    public SKColor CoverColor { get; set; } = ColorHelper.DarkBg;
    public float CoverOpacity { get; set; } = 1f;
    public string? CoverText { get; set; }
    public SKColor TextColor { get; set; } = ColorHelper.NeonCyan;
    public float TextSize { get; set; } = 24f;

    public void Render(SKCanvas canvas, SKRect bounds)
    {
        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(CoverColor, CoverOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawRect(bounds, paint);

        if (!string.IsNullOrEmpty(CoverText))
        {
            using var textPaint = new SKPaint
            {
                Color = TextColor,
                TextSize = TextSize,
                IsAntialias = true,
                TextAlign = SKTextAlign.Center
            };

            using var textPath = SKPath.ParseSvgPathData($"M {bounds.MidX} {bounds.MidY}");
            if (textPath != null)
            {
                using var fillPaint = new SKPaint
                {
                    Color = TextColor,
                    TextSize = TextSize,
                    IsAntialias = true,
                    TextAlign = SKTextAlign.Center,
                    Style = SKPaintStyle.Fill
                };
                canvas.DrawText(CoverText, bounds.MidX, bounds.MidY, fillPaint);
            }
            else
            {
                canvas.DrawText(CoverText, bounds.MidX, bounds.MidY, textPaint);
            }
        }
    }

    public void RenderPartial(SKCanvas canvas, SKRect bounds, SKRect revealRect)
    {
        using var path = new SKPath();
        path.AddRect(bounds);
        using var revealPath = new SKPath();
        revealPath.AddRect(revealRect);
        path.Op(revealPath, SKPathOp.Difference);

        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(CoverColor, CoverOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawPath(path, paint);
    }

    public void RenderWithGradient(SKCanvas canvas, SKRect bounds, SKPoint gradientCenter, float innerRadius, float outerRadius)
    {
        using var shader = SKShader.CreateRadialGradient(
            gradientCenter, outerRadius,
            new SKColor[] { ColorHelper.WithAlpha(CoverColor, 0f), ColorHelper.WithAlpha(CoverColor, CoverOpacity) },
            new float[] { innerRadius / outerRadius, 1f },
            SKShaderTileMode.Clamp);

        using var paint = new SKPaint
        {
            Shader = shader,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawRect(bounds, paint);
    }

    public void RenderTransition(SKCanvas canvas, SKRect bounds, float progress, ScreenCoverTransition transition)
    {
        progress = Math.Clamp(progress, 0f, 1f);

        switch (transition)
        {
            case ScreenCoverTransition.Fade:
                RenderFade(canvas, bounds, progress);
                break;
            case ScreenCoverTransition.SlideLeft:
                RenderSlideLeft(canvas, bounds, progress);
                break;
            case ScreenCoverTransition.SlideTop:
                RenderSlideTop(canvas, bounds, progress);
                break;
            case ScreenCoverTransition.CircleIris:
                RenderCircleIris(canvas, bounds, progress);
                break;
        }
    }

    private void RenderFade(SKCanvas canvas, SKRect bounds, float progress)
    {
        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(CoverColor, progress * CoverOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawRect(bounds, paint);
    }

    private void RenderSlideLeft(SKCanvas canvas, SKRect bounds, float progress)
    {
        float revealX = bounds.Left + bounds.Width * progress;
        var coverRect = new SKRect(bounds.Left, bounds.Top, revealX, bounds.Bottom);
        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(CoverColor, CoverOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawRect(coverRect, paint);
    }

    private void RenderSlideTop(SKCanvas canvas, SKRect bounds, float progress)
    {
        float revealY = bounds.Top + bounds.Height * progress;
        var coverRect = new SKRect(bounds.Left, bounds.Top, bounds.Right, revealY);
        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(CoverColor, CoverOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawRect(coverRect, paint);
    }

    private void RenderCircleIris(SKCanvas canvas, SKRect bounds, float progress)
    {
        float radius = MathF.Max(bounds.Width, bounds.Height) * (1f - progress);
        using var path = new SKPath();
        path.AddRect(bounds);
        using var circlePath = new SKPath();
        circlePath.AddCircle(bounds.MidX, bounds.MidY, radius);
        path.Op(circlePath, SKPathOp.Difference);

        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(CoverColor, CoverOpacity),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawPath(path, paint);
    }
}

public enum ScreenCoverTransition
{
    Fade,
    SlideLeft,
    SlideTop,
    CircleIris
}
