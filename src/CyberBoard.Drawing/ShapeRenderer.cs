using CyberBoard.Core.Enums;
using SkiaSharp;

namespace CyberBoard.Drawing;

public class ShapeRenderer
{
    public void Render(SKCanvas canvas, ShapeTools shapeType, SKRect bounds, ShapeRenderOptions options)
    {
        canvas.Save();
        if (options.Rotation != 0f)
        {
            var center = new SKPoint(bounds.MidX, bounds.MidY);
            var matrix = GeometryHelper.CreateRotationAround(center, options.Rotation);
            canvas.SetMatrix(matrix);
        }

        using var fillPaint = CreateFillPaint(options.FillColor, options.FillAlpha);
        using var strokePaint = CreateStrokePaint(options.StrokeColor, options.StrokeWidth, options.StrokeAlpha);

        SKPath? path = shapeType switch
        {
            ShapeTools.Rectangle => CreateRectPath(bounds),
            ShapeTools.RoundedRectangle => GeometryHelper.CreateRoundedRectPath(bounds, options.CornerRadius, options.CornerRadius),
            ShapeTools.Circle => CreateCirclePath(bounds),
            ShapeTools.Ellipse => CreateEllipsePath(bounds),
            ShapeTools.Triangle => GeometryHelper.CreateTrianglePath(bounds),
            ShapeTools.Diamond => GeometryHelper.CreateDiamondPath(bounds),
            ShapeTools.Arrow => GeometryHelper.CreateArrowPath(bounds),
            ShapeTools.DoubleArrow => GeometryHelper.CreateDoubleArrowPath(bounds),
            ShapeTools.Polygon => GeometryHelper.CreatePolygonPath(GeometryHelper.GeneratePolygon(options.PolygonSides, MathF.Min(bounds.Width, bounds.Height) / 2f, new SKPoint(bounds.MidX, bounds.MidY))),
            ShapeTools.Star => GeometryHelper.CreateStarPath(options.StarPoints, MathF.Min(bounds.Width, bounds.Height) / 2f, MathF.Min(bounds.Width, bounds.Height) / 4f, new SKPoint(bounds.MidX, bounds.MidY)),
            ShapeTools.BezierCurve => CreateBezierPath(bounds, options.ControlPoints),
            ShapeTools.Spline => CreateSplinePath(bounds, options.ControlPoints),
            _ => null
        };

        if (path != null)
        {
            if (options.Filled)
                canvas.DrawPath(path, fillPaint);
            if (options.Stroked)
                canvas.DrawPath(path, strokePaint);
            path.Dispose();
        }

        canvas.Restore();
    }

    public void RenderArrow(SKCanvas canvas, SKPoint from, SKPoint to, float strokeWidth, SKColor color, float headSize)
    {
        using var paint = CreateStrokePaint(color, strokeWidth, 1f);
        paint.StrokeCap = SKStrokeCap.Round;
        canvas.DrawLine(from.X, from.Y, to.X, to.Y, paint);

        float angle = GeometryHelper.AngleBetween(from, to);
        var head1 = new SKPoint(
            to.X - headSize * MathF.Cos(angle - MathF.PI / 6f),
            to.Y - headSize * MathF.Sin(angle - MathF.PI / 6f));
        var head2 = new SKPoint(
            to.X - headSize * MathF.Cos(angle + MathF.PI / 6f),
            to.Y - headSize * MathF.Sin(angle + MathF.PI / 6f));

        paint.Style = SKPaintStyle.Fill;
        using var arrowPath = new SKPath();
        arrowPath.MoveTo(to);
        arrowPath.LineTo(head1);
        arrowPath.LineTo(head2);
        arrowPath.Close();
        canvas.DrawPath(arrowPath, paint);
    }

    public void RenderDoubleArrow(SKCanvas canvas, SKPoint from, SKPoint to, float strokeWidth, SKColor color, float headSize)
    {
        using var paint = CreateStrokePaint(color, strokeWidth, 1f);
        paint.StrokeCap = SKStrokeCap.Round;
        canvas.DrawLine(from.X, from.Y, to.X, to.Y, paint);

        float angle = GeometryHelper.AngleBetween(from, to);

        var head1a = new SKPoint(
            to.X - headSize * MathF.Cos(angle - MathF.PI / 6f),
            to.Y - headSize * MathF.Sin(angle - MathF.PI / 6f));
        var head1b = new SKPoint(
            to.X - headSize * MathF.Cos(angle + MathF.PI / 6f),
            to.Y - headSize * MathF.Sin(angle + MathF.PI / 6f));

        var head2a = new SKPoint(
            from.X + headSize * MathF.Cos(angle - MathF.PI / 6f),
            from.Y + headSize * MathF.Sin(angle - MathF.PI / 6f));
        var head2b = new SKPoint(
            from.X + headSize * MathF.Cos(angle + MathF.PI / 6f),
            from.Y + headSize * MathF.Sin(angle + MathF.PI / 6f));

        paint.Style = SKPaintStyle.Fill;
        using var arrowPath1 = new SKPath();
        arrowPath1.MoveTo(to);
        arrowPath1.LineTo(head1a);
        arrowPath1.LineTo(head1b);
        arrowPath1.Close();
        canvas.DrawPath(arrowPath1, paint);

        using var arrowPath2 = new SKPath();
        arrowPath2.MoveTo(from);
        arrowPath2.LineTo(head2a);
        arrowPath2.LineTo(head2b);
        arrowPath2.Close();
        canvas.DrawPath(arrowPath2, paint);
    }

    public void RenderBezier(SKCanvas canvas, SKPoint p0, SKPoint p1, SKPoint p2, float strokeWidth, SKColor color)
    {
        using var path = new SKPath();
        path.MoveTo(p0);
        path.QuadTo(p1, p2);
        using var paint = CreateStrokePaint(color, strokeWidth, 1f);
        paint.StrokeCap = SKStrokeCap.Round;
        canvas.DrawPath(path, paint);
    }

    public void RenderCubicBezier(SKCanvas canvas, SKPoint p0, SKPoint p1, SKPoint p2, SKPoint p3, float strokeWidth, SKColor color)
    {
        using var path = new SKPath();
        path.MoveTo(p0);
        path.CubicTo(p1, p2, p3);
        using var paint = CreateStrokePaint(color, strokeWidth, 1f);
        paint.StrokeCap = SKStrokeCap.Round;
        canvas.DrawPath(path, paint);
    }

    public void RenderSelectionHandles(SKCanvas canvas, SKRect bounds, float handleSize)
    {
        using var handlePaint = new SKPaint
        {
            Color = ColorHelper.HandleFill,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        using var borderPaint = new SKPaint
        {
            Color = ColorHelper.HandleStroke,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1f,
            IsAntialias = true
        };

        var handles = GetHandlePositions(bounds, handleSize);
        foreach (var handle in handles)
        {
            canvas.DrawRect(handle, handlePaint);
            canvas.DrawRect(handle, borderPaint);
        }
    }

    public SKRect[] GetHandlePositions(SKRect bounds, float handleSize)
    {
        float hs = handleSize / 2f;
        return new SKRect[]
        {
            new(bounds.Left - hs, bounds.Top - hs, bounds.Left + hs, bounds.Top + hs),
            new(bounds.MidX - hs, bounds.Top - hs, bounds.MidX + hs, bounds.Top + hs),
            new(bounds.Right - hs, bounds.Top - hs, bounds.Right + hs, bounds.Top + hs),
            new(bounds.Right - hs, bounds.MidY - hs, bounds.Right + hs, bounds.MidY + hs),
            new(bounds.Right - hs, bounds.Bottom - hs, bounds.Right + hs, bounds.Bottom + hs),
            new(bounds.MidX - hs, bounds.Bottom - hs, bounds.MidX + hs, bounds.Bottom + hs),
            new(bounds.Left - hs, bounds.Bottom - hs, bounds.Left + hs, bounds.Bottom + hs),
            new(bounds.Left - hs, bounds.MidY - hs, bounds.Left + hs, bounds.MidY + hs)
        };
    }

    public static SKPath RecognizeShape(SKPoint[] points, float tolerance)
    {
        if (GeometryHelper.IsApproximatelyLinear(points, tolerance))
        {
            var path = new SKPath();
            path.MoveTo(points[0]);
            path.LineTo(points[^1]);
            return path;
        }
        if (GeometryHelper.IsApproximatelyRectangular(points, tolerance))
        {
            var bounds = GeometryHelper.GetBoundsFromPoints(points);
            return CreateRectPath(bounds);
        }
        if (GeometryHelper.IsApproximatelyCircular(points, tolerance))
        {
            var bounds = GeometryHelper.GetBoundsFromPoints(points);
            return CreateCirclePath(bounds);
        }
        var defaultPath = new SKPath();
        defaultPath.MoveTo(points[0]);
        for (int i = 1; i < points.Length; i++)
            defaultPath.LineTo(points[i]);
        return defaultPath;
    }

    private static SKPath CreateRectPath(SKRect bounds)
    {
        var path = new SKPath();
        path.AddRect(bounds);
        return path;
    }

    private static SKPath CreateCirclePath(SKRect bounds)
    {
        var path = new SKPath();
        path.AddOval(bounds);
        return path;
    }

    private static SKPath CreateEllipsePath(SKRect bounds)
    {
        var path = new SKPath();
        path.AddOval(bounds);
        return path;
    }

    private static SKPath CreateBezierPath(SKRect bounds, SKPoint[]? controlPoints)
    {
        var path = new SKPath();
        if (controlPoints != null && controlPoints.Length >= 2)
        {
            path.MoveTo(bounds.Left, bounds.MidY);
            path.QuadTo(controlPoints[0], controlPoints[1]);
        }
        else
        {
            path.MoveTo(bounds.Left, bounds.MidY);
            path.QuadTo(bounds.MidX, bounds.Top, bounds.Right, bounds.MidY);
        }
        return path;
    }

    private static SKPath CreateSplinePath(SKRect bounds, SKPoint[]? controlPoints)
    {
        var path = new SKPath();
        if (controlPoints != null && controlPoints.Length >= 3)
        {
            path.MoveTo(controlPoints[0]);
            for (int i = 1; i < controlPoints.Length - 1; i += 2)
            {
                if (i + 1 < controlPoints.Length)
                    path.CubicTo(controlPoints[i], controlPoints[i + 1],
                        i + 2 < controlPoints.Length ? controlPoints[i + 2] : controlPoints[^1]);
            }
        }
        else
        {
            path.MoveTo(bounds.Left, bounds.MidY);
            path.CubicTo(
                new SKPoint(bounds.Left + bounds.Width * 0.25f, bounds.Top),
                new SKPoint(bounds.Right - bounds.Width * 0.25f, bounds.Bottom),
                new SKPoint(bounds.Right, bounds.MidY));
        }
        return path;
    }

    private static SKPaint CreateFillPaint(SKColor color, float alpha)
    {
        return new SKPaint
        {
            Color = ColorHelper.WithAlpha(color, alpha),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
    }

    private static SKPaint CreateStrokePaint(SKColor color, float strokeWidth, float alpha)
    {
        return new SKPaint
        {
            Color = ColorHelper.WithAlpha(color, alpha),
            StrokeWidth = strokeWidth,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true
        };
    }
}

public class ShapeRenderOptions
{
    public SKColor FillColor { get; set; } = ColorHelper.NeonCyan;
    public SKColor StrokeColor { get; set; } = ColorHelper.NeonCyan;
    public float FillAlpha { get; set; } = 0.2f;
    public float StrokeAlpha { get; set; } = 1f;
    public float StrokeWidth { get; set; } = 2f;
    public float Rotation { get; set; }
    public float CornerRadius { get; set; } = 8f;
    public bool Filled { get; set; } = true;
    public bool Stroked { get; set; } = true;
    public int PolygonSides { get; set; } = 5;
    public int StarPoints { get; set; } = 5;
    public SKPoint[]? ControlPoints { get; set; }
}
