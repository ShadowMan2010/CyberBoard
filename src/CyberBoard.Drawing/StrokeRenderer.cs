using SkiaSharp;

namespace CyberBoard.Drawing;

public class StrokeRenderer
{
    public void Render(SKCanvas canvas, SKPoint[] points, float[]? pressures, StrokeStyle style, float baseWidth, SKColor color)
    {
        if (points.Length < 2) return;

        switch (style)
        {
            case StrokeStyle.Normal:
                RenderNormal(canvas, points, pressures, baseWidth, color);
                break;
            case StrokeStyle.NeonGlow:
                RenderNeonGlow(canvas, points, pressures, baseWidth, color);
                break;
            case StrokeStyle.Highlighter:
                RenderHighlighter(canvas, points, pressures, baseWidth, color);
                break;
            case StrokeStyle.CalligraphyPen:
                RenderCalligraphyPen(canvas, points, pressures, baseWidth, color);
                break;
            case StrokeStyle.Airbrush:
                RenderAirbrush(canvas, points, pressures, baseWidth, color);
                break;
            case StrokeStyle.Watercolor:
                RenderWatercolor(canvas, points, pressures, baseWidth, color);
                break;
        }
    }

    private void RenderNormal(SKCanvas canvas, SKPoint[] points, float[]? pressures, float baseWidth, SKColor color)
    {
        using var path = BuildPressurePath(points, pressures, baseWidth);
        using var paint = CreateBasePaint(color);
        paint.StrokeWidth = 1f;
        paint.Style = SKPaintStyle.Stroke;
        canvas.DrawPath(path, paint);
    }

    private void RenderNeonGlow(SKCanvas canvas, SKPoint[] points, float[]? pressures, float baseWidth, SKColor color)
    {
        using var path = BuildSmoothPath(points);

        using var glowPaint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(color, 0.15f),
            StrokeWidth = baseWidth * 4f,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, baseWidth * 2f)
        };
        canvas.DrawPath(path, glowPaint);

        using var midGlow = new SKPaint
        {
            Color = ColorHelper.WithAlpha(color, 0.4f),
            StrokeWidth = baseWidth * 2f,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true,
            MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, baseWidth)
        };
        canvas.DrawPath(path, midGlow);

        using var corePaint = new SKPaint
        {
            Color = ColorHelper.Brighten(color, 0.3f),
            StrokeWidth = baseWidth,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true
        };
        canvas.DrawPath(path, corePaint);
    }

    private void RenderHighlighter(SKCanvas canvas, SKPoint[] points, float[]? pressures, float baseWidth, SKColor color)
    {
        var highlightColor = ColorHelper.WithAlpha(color, 0.35f);
        using var path = BuildSmoothPath(points);
        using var paint = new SKPaint
        {
            Color = highlightColor,
            StrokeWidth = baseWidth * 2.5f,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true,
            BlendMode = SKBlendMode.Multiply
        };
        canvas.DrawPath(path, paint);
    }

    private void RenderCalligraphyPen(SKCanvas canvas, SKPoint[] points, float[]? pressures, float baseWidth, SKColor color)
    {
        if (points.Length < 2) return;

        float calligraphyAngle = MathF.PI / 6f;
        using var paint = CreateBasePaint(color);
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeCap = SKStrokeCap.Butt;

        for (int i = 0; i < points.Length - 1; i++)
        {
            float dx = points[i + 1].X - points[i].X;
            float dy = points[i + 1].Y - points[i].Y;
            float strokeAngle = MathF.Atan2(dy, dx);
            float relativeAngle = strokeAngle - calligraphyAngle;
            float pressure = pressures != null && i < pressures.Length ? pressures[i] : 0.5f;
            float width = baseWidth * (0.3f + 0.7f * MathF.Abs(MathF.Sin(relativeAngle))) * (0.5f + pressure * 0.5f);

            paint.StrokeWidth = width;
            canvas.DrawLine(points[i].X, points[i].Y, points[i + 1].X, points[i + 1].Y, paint);
        }
    }

    private void RenderAirbrush(SKCanvas canvas, SKPoint[] points, float[]? pressures, float baseWidth, SKColor color)
    {
        var random = new Random(42);
        float radius = baseWidth * 2f;
        int density = (int)(baseWidth * 3f);

        using var paint = new SKPaint
        {
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };

        foreach (var point in points)
        {
            float pressure = 0.5f;
            if (pressures != null)
            {
                int idx = Array.IndexOf(points, point);
                if (idx >= 0 && idx < pressures.Length)
                    pressure = pressures[idx];
            }

            int count = (int)(density * pressure);
            for (int i = 0; i < count; i++)
            {
                float angle = (float)(random.NextDouble() * 2.0 * Math.PI);
                float dist = (float)(random.NextDouble() * radius * Math.Sqrt(random.NextDouble()));
                float x = point.X + dist * MathF.Cos(angle);
                float y = point.Y + dist * MathF.Sin(angle);
                float alpha = 0.1f * (1f - dist / radius) * pressure;
                paint.Color = ColorHelper.WithAlpha(color, alpha);
                float dotSize = 0.5f + (float)random.NextDouble() * 1.5f;
                canvas.DrawCircle(x, y, dotSize, paint);
            }
        }
    }

    private void RenderWatercolor(SKCanvas canvas, SKPoint[] points, float[]? pressures, float baseWidth, SKColor color)
    {
        if (points.Length < 2) return;

        var random = new Random(42);
        int layers = 5;

        for (int layer = 0; layer < layers; layer++)
        {
            float alpha = 0.08f + layer * 0.02f;
            float widthVariation = baseWidth * (1.5f - layer * 0.1f);
            float offset = (layer - layers / 2f) * baseWidth * 0.15f;

            using var path = new SKPath();
            var offsetPoints = new SKPoint[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                float nx = (float)(random.NextDouble() - 0.5) * baseWidth * 0.2f;
                float ny = (float)(random.NextDouble() - 0.5) * baseWidth * 0.2f;
                offsetPoints[i] = new SKPoint(points[i].X + nx + offset, points[i].Y + ny);
            }

            path.MoveTo(offsetPoints[0]);
            for (int i = 1; i < offsetPoints.Length - 1; i++)
            {
                float cpx = (offsetPoints[i].X + offsetPoints[i + 1].X) / 2f;
                float cpy = (offsetPoints[i].Y + offsetPoints[i + 1].Y) / 2f;
                path.QuadTo(offsetPoints[i], new SKPoint(cpx, cpy));
            }
            path.LineTo(offsetPoints[^1]);

            using var paint = new SKPaint
            {
                Color = ColorHelper.WithAlpha(color, alpha),
                StrokeWidth = widthVariation,
                Style = SKPaintStyle.Stroke,
                StrokeCap = SKStrokeCap.Round,
                StrokeJoin = SKStrokeJoin.Round,
                IsAntialias = true,
                MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, baseWidth * 0.3f)
            };
            canvas.DrawPath(path, paint);
        }
    }

    private SKPath BuildPressurePath(SKPoint[] points, float[]? pressures, float baseWidth)
    {
        var path = new SKPath();
        if (points.Length < 2) return path;

        path.MoveTo(points[0]);
        for (int i = 1; i < points.Length; i++)
        {
            path.LineTo(points[i].X, points[i].Y);
        }
        return path;
    }

    private SKPath BuildSmoothPath(SKPoint[] points)
    {
        var path = new SKPath();
        if (points.Length == 0) return path;

        path.MoveTo(points[0]);
        if (points.Length == 2)
        {
            path.LineTo(points[1]);
            return path;
        }

        for (int i = 1; i < points.Length - 1; i++)
        {
            float cpx = (points[i].X + points[i + 1].X) / 2f;
            float cpy = (points[i].Y + points[i + 1].Y) / 2f;
            path.QuadTo(points[i], new SKPoint(cpx, cpy));
        }
        path.LineTo(points[^1]);
        return path;
    }

    private static SKPaint CreateBasePaint(SKColor color)
    {
        return new SKPaint
        {
            Color = color,
            Style = SKPaintStyle.Fill,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true
        };
    }
}

public enum StrokeStyle
{
    Normal,
    NeonGlow,
    Highlighter,
    CalligraphyPen,
    Airbrush,
    Watercolor
}
