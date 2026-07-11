using SkiaSharp;

namespace CyberBoard.Drawing;

public static class HitTestHelper
{
    public static bool HitTestPoint(SKPoint point, SKRect bounds)
    {
        return bounds.Contains(point.X, point.Y);
    }

    public static bool HitTestPoint(SKPoint point, SKRect bounds, float tolerance)
    {
        var inflated = GeometryHelper.InflateRect(bounds, tolerance);
        return inflated.Contains(point.X, point.Y);
    }

    public static bool HitTestStroke(SKPoint point, SKPoint[] strokePoints, float strokeWidth, float tolerance)
    {
        float threshold = strokeWidth / 2f + tolerance;
        for (int i = 0; i < strokePoints.Length - 1; i++)
        {
            if (GeometryHelper.PointNearLine(point, strokePoints[i], strokePoints[i + 1], threshold))
                return true;
        }
        return false;
    }

    public static bool HitTestStroke(SKPoint point, SKPath path, float strokeWidth, float tolerance)
    {
        float threshold = strokeWidth / 2f + tolerance;
        using var measure = new SKPathMeasure(path, false);
        float length = measure.Length;
        int samples = Math.Max(20, (int)(length / 2f));
        var position = new SKPoint();
        for (int i = 0; i <= samples; i++)
        {
            float dist = length * i / samples;
            if (measure.GetPosition(dist, out position))
            {
                if (GeometryHelper.Distance(point, position) <= threshold)
                    return true;
            }
        }
        return false;
    }

    public static bool HitTestCircle(SKPoint point, SKPoint center, float radius, float tolerance)
    {
        float dist = GeometryHelper.Distance(point, center);
        return MathF.Abs(dist - radius) <= tolerance;
    }

    public static bool HitTestEllipse(SKPoint point, SKPoint center, float rx, float ry, float tolerance)
    {
        float nx = (point.X - center.X) / rx;
        float ny = (point.Y - center.Y) / ry;
        float dist = MathF.Sqrt(nx * nx + ny * ny);
        return MathF.Abs(dist - 1f) <= tolerance;
    }

    public static bool HitTestLine(SKPoint point, SKPoint start, SKPoint end, float strokeWidth, float tolerance)
    {
        float threshold = strokeWidth / 2f + tolerance;
        return GeometryHelper.DistanceToLine(point, start, end) <= threshold;
    }

    public static bool HitTestPolygon(SKPoint point, SKPoint[] vertices)
    {
        bool inside = false;
        int j = vertices.Length - 1;
        for (int i = 0; i < vertices.Length; i++)
        {
            if ((vertices[i].Y > point.Y) != (vertices[j].Y > point.Y) &&
                point.X < (vertices[j].X - vertices[i].X) * (point.Y - vertices[i].Y) / (vertices[j].Y - vertices[i].Y) + vertices[i].X)
            {
                inside = !inside;
            }
            j = i;
        }
        return inside;
    }

    public static bool HitTestPolygonStroke(SKPoint point, SKPoint[] vertices, float strokeWidth, float tolerance)
    {
        float threshold = strokeWidth / 2f + tolerance;
        for (int i = 0; i < vertices.Length; i++)
        {
            int next = (i + 1) % vertices.Length;
            if (GeometryHelper.DistanceToLine(point, vertices[i], vertices[next]) <= threshold)
                return true;
        }
        return false;
    }

    public static bool HitTestPolygon(SKPoint point, SKPoint[] vertices, float strokeWidth, float tolerance, bool filled)
    {
        if (filled)
            return HitTestPolygon(point, vertices);
        return HitTestPolygonStroke(point, vertices, strokeWidth, tolerance);
    }

    public static bool HitTestBezier(SKPoint point, SKPoint p0, SKPoint p1, SKPoint p2, float strokeWidth, float tolerance)
    {
        float threshold = strokeWidth / 2f + tolerance;
        int samples = 40;
        SKPoint prev = p0;
        for (int i = 1; i <= samples; i++)
        {
            float t = (float)i / samples;
            SKPoint current = GeometryHelper.QuadraticBezier(p0, p1, p2, t);
            if (GeometryHelper.DistanceToLine(point, prev, current) <= threshold)
                return true;
            prev = current;
        }
        return false;
    }

    public static bool HitTestCubicBezier(SKPoint point, SKPoint p0, SKPoint p1, SKPoint p2, SKPoint p3, float strokeWidth, float tolerance)
    {
        float threshold = strokeWidth / 2f + tolerance;
        int samples = 40;
        SKPoint prev = p0;
        for (int i = 1; i <= samples; i++)
        {
            float t = (float)i / samples;
            SKPoint current = GeometryHelper.CubicBezier(p0, p1, p2, p3, t);
            if (GeometryHelper.DistanceToLine(point, prev, current) <= threshold)
                return true;
            prev = current;
        }
        return false;
    }

    public static bool HitTestArrow(SKPoint point, SKRect bounds, float strokeWidth, float tolerance)
    {
        var path = GeometryHelper.CreateArrowPath(bounds);
        return HitTestStroke(point, path, strokeWidth, tolerance);
    }

    public static SKRect GetRotatedBounds(SKRect bounds, SKPoint center, float radians)
    {
        var corners = new SKPoint[]
        {
            new(bounds.Left, bounds.Top),
            new(bounds.Right, bounds.Top),
            new(bounds.Right, bounds.Bottom),
            new(bounds.Left, bounds.Bottom)
        };
        for (int i = 0; i < corners.Length; i++)
            corners[i] = GeometryHelper.RotatePoint(corners[i], center, radians);
        return GeometryHelper.GetBoundsFromPoints(corners);
    }

    public static int FindNearestPointIndex(SKPoint point, SKPoint[] points)
    {
        int nearest = -1;
        float minDist = float.MaxValue;
        for (int i = 0; i < points.Length; i++)
        {
            float d = GeometryHelper.DistanceSquared(point, points[i]);
            if (d < minDist)
            {
                minDist = d;
                nearest = i;
            }
        }
        return nearest;
    }

    public static bool HitTestRotatedPoint(SKPoint point, SKRect bounds, SKPoint center, float radians)
    {
        var inverse = GeometryHelper.CreateRotationAround(center, -radians);
        var mapped = inverse.MapPoint(point);
        return bounds.Contains(mapped.X, mapped.Y);
    }
}
