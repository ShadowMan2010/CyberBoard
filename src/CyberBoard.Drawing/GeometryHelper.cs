using System.Numerics;
using SkiaSharp;

namespace CyberBoard.Drawing;

public static class GeometryHelper
{
    public static float Distance(SKPoint a, SKPoint b)
    {
        float dx = b.X - a.X;
        float dy = b.Y - a.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    public static float DistanceSquared(SKPoint a, SKPoint b)
    {
        float dx = b.X - a.X;
        float dy = b.Y - a.Y;
        return dx * dx + dy * dy;
    }

    public static float AngleBetween(SKPoint center, SKPoint target)
    {
        return MathF.Atan2(target.Y - center.Y, target.X - center.X);
    }

    public static float AngleBetweenDegrees(SKPoint center, SKPoint target)
    {
        return AngleBetween(center, target) * (180f / MathF.PI);
    }

    public static float AngleBetweenPoints(SKPoint from, SKPoint center, SKPoint to)
    {
        float a1 = AngleBetween(center, from);
        float a2 = AngleBetween(center, to);
        float diff = a2 - a1;
        while (diff > MathF.PI) diff -= 2f * MathF.PI;
        while (diff < -MathF.PI) diff += 2f * MathF.PI;
        return diff;
    }

    public static SKPoint Lerp(SKPoint a, SKPoint b, float t)
    {
        return new SKPoint(
            a.X + (b.X - a.X) * t,
            a.Y + (b.Y - a.Y) * t);
    }

    public static SKPoint QuadraticBezier(SKPoint p0, SKPoint p1, SKPoint p2, float t)
    {
        float u = 1f - t;
        return new SKPoint(
            u * u * p0.X + 2f * u * t * p1.X + t * t * p2.X,
            u * u * p0.Y + 2f * u * t * p1.Y + t * t * p2.Y);
    }

    public static SKPoint CubicBezier(SKPoint p0, SKPoint p1, SKPoint p2, SKPoint p3, float t)
    {
        float u = 1f - t;
        float u2 = u * u;
        float u3 = u2 * u;
        float t2 = t * t;
        float t3 = t2 * t;
        return new SKPoint(
            u3 * p0.X + 3f * u2 * t * p1.X + 3f * u * t2 * p2.X + t3 * p3.X,
            u3 * p0.Y + 3f * u2 * t * p1.Y + 3f * u * t2 * p2.Y + t3 * p3.Y);
    }

    public static SKPoint QuadraticBezierDerivative(SKPoint p0, SKPoint p1, SKPoint p2, float t)
    {
        float u = 1f - t;
        return new SKPoint(
            2f * u * (p1.X - p0.X) + 2f * t * (p2.X - p1.X),
            2f * u * (p1.Y - p0.Y) + 2f * t * (p2.Y - p1.Y));
    }

    public static SKPoint CubicBezierDerivative(SKPoint p0, SKPoint p1, SKPoint p2, SKPoint p3, float t)
    {
        float u = 1f - t;
        return new SKPoint(
            3f * u * u * (p1.X - p0.X) + 6f * u * t * (p2.X - p1.X) + 3f * t * t * (p3.X - p2.X),
            3f * u * u * (p1.Y - p0.Y) + 6f * u * t * (p2.Y - p1.Y) + 3f * t * t * (p3.Y - p2.Y));
    }

    public static float BezierLength(SKPoint p0, SKPoint p1, SKPoint p2, int segments = 20)
    {
        float length = 0f;
        SKPoint prev = p0;
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            SKPoint current = QuadraticBezier(p0, p1, p2, t);
            length += Distance(prev, current);
            prev = current;
        }
        return length;
    }

    public static float CubicBezierLength(SKPoint p0, SKPoint p1, SKPoint p2, SKPoint p3, int segments = 20)
    {
        float length = 0f;
        SKPoint prev = p0;
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            SKPoint current = CubicBezier(p0, p1, p2, p3, t);
            length += Distance(prev, current);
            prev = current;
        }
        return length;
    }

    public static float DistanceToLine(SKPoint point, SKPoint lineStart, SKPoint lineEnd)
    {
        float l2 = DistanceSquared(lineStart, lineEnd);
        if (l2 == 0f) return Distance(point, lineStart);
        float t = Math.Clamp(
            ((point.X - lineStart.X) * (lineEnd.X - lineStart.X) + (point.Y - lineStart.Y) * (lineEnd.Y - lineStart.Y)) / l2,
            0f, 1f);
        SKPoint projection = new SKPoint(
            lineStart.X + t * (lineEnd.X - lineStart.X),
            lineStart.Y + t * (lineEnd.Y - lineStart.Y));
        return Distance(point, projection);
    }

    public static float DistanceToQuadraticBezier(SKPoint point, SKPoint p0, SKPoint p1, SKPoint p2, int samples = 50)
    {
        float minDist = float.MaxValue;
        for (int i = 0; i <= samples; i++)
        {
            float t = (float)i / samples;
            SKPoint bp = QuadraticBezier(p0, p1, p2, t);
            float d = DistanceSquared(point, bp);
            if (d < minDist) minDist = d;
        }
        return MathF.Sqrt(minDist);
    }

    public static SKRect GetBoundsFromPoints(ReadOnlySpan<SKPoint> points)
    {
        if (points.Length == 0) return SKRect.Empty;
        float minX = points[0].X, minY = points[0].Y;
        float maxX = points[0].X, maxY = points[0].Y;
        for (int i = 1; i < points.Length; i++)
        {
            if (points[i].X < minX) minX = points[i].X;
            if (points[i].Y < minY) minY = points[i].Y;
            if (points[i].X > maxX) maxX = points[i].X;
            if (points[i].Y > maxY) maxY = points[i].Y;
        }
        return new SKRect(minX, minY, maxX, maxY);
    }

    public static SKPoint GetCentroid(ReadOnlySpan<SKPoint> points)
    {
        if (points.Length == 0) return SKPoint.Empty;
        float cx = 0, cy = 0;
        for (int i = 0; i < points.Length; i++)
        {
            cx += points[i].X;
            cy += points[i].Y;
        }
        return new SKPoint(cx / points.Length, cy / points.Length);
    }

    public static SKPoint[] GeneratePolygon(int sides, float radius, SKPoint center)
    {
        var points = new SKPoint[sides];
        float angleStep = 2f * MathF.PI / sides;
        float startAngle = -MathF.PI / 2f;
        for (int i = 0; i < sides; i++)
        {
            float angle = startAngle + i * angleStep;
            points[i] = new SKPoint(
                center.X + radius * MathF.Cos(angle),
                center.Y + radius * MathF.Sin(angle));
        }
        return points;
    }

    public static SKPoint[] GenerateStar(int points, float outerRadius, float innerRadius, SKPoint center)
    {
        var result = new SKPoint[points * 2];
        float angleStep = MathF.PI / points;
        float startAngle = -MathF.PI / 2f;
        for (int i = 0; i < points * 2; i++)
        {
            float angle = startAngle + i * angleStep;
            float r = i % 2 == 0 ? outerRadius : innerRadius;
            result[i] = new SKPoint(
                center.X + r * MathF.Cos(angle),
                center.Y + r * MathF.Sin(angle));
        }
        return result;
    }

    public static SKRect InflateRect(SKRect rect, float amount)
    {
        return new SKRect(
            rect.Left - amount,
            rect.Top - amount,
            rect.Right + amount,
            rect.Bottom + amount);
    }

    public static bool PointInRect(SKPoint point, SKRect rect)
    {
        return point.X >= rect.Left && point.X <= rect.Right &&
               point.Y >= rect.Top && point.Y <= rect.Bottom;
    }

    public static bool PointInCircle(SKPoint point, SKPoint center, float radius)
    {
        return DistanceSquared(point, center) <= radius * radius;
    }

    public static bool PointNearLine(SKPoint point, SKPoint lineStart, SKPoint lineEnd, float threshold)
    {
        return DistanceToLine(point, lineStart, lineEnd) <= threshold;
    }

    public static bool PointNearPoint(SKPoint a, SKPoint b, float threshold)
    {
        return DistanceSquared(a, b) <= threshold * threshold;
    }

    public static SKPoint RotatePoint(SKPoint point, SKPoint center, float radians)
    {
        float cos = MathF.Cos(radians);
        float sin = MathF.Sin(radians);
        float dx = point.X - center.X;
        float dy = point.Y - center.Y;
        return new SKPoint(
            center.X + dx * cos - dy * sin,
            center.Y + dx * sin + dy * cos);
    }

    public static SKPoint ScalePoint(SKPoint point, SKPoint center, float scaleX, float scaleY)
    {
        return new SKPoint(
            center.X + (point.X - center.X) * scaleX,
            center.Y + (point.Y - center.Y) * scaleY);
    }

    public static SKMatrix CreateRotationAround(SKPoint center, float radians)
    {
        float cos = MathF.Cos(radians);
        float sin = MathF.Sin(radians);
        var m = SKMatrix.Identity;
        m.ScaleX = cos;
        m.SkewX = sin;
        m.SkewY = -sin;
        m.ScaleY = cos;
        m.TransX = center.X * (1f - cos) + center.Y * sin;
        m.TransY = center.Y * (1f - cos) - center.X * sin;
        return m;
    }

    public static SKMatrix CreateScaleAround(SKPoint center, float scaleX, float scaleY)
    {
        var m = SKMatrix.Identity;
        m.ScaleX = scaleX;
        m.ScaleY = scaleY;
        m.TransX = center.X * (1f - scaleX);
        m.TransY = center.Y * (1f - scaleY);
        return m;
    }

    public static SKMatrix CreateTranslation(float dx, float dy)
    {
        return SKMatrix.CreateTranslation(dx, dy);
    }

    public static SKPath CreateRoundedRectPath(SKRect rect, float rx, float ry)
    {
        var path = new SKPath();
        path.AddRoundRect(rect, rx, ry);
        return path;
    }

    public static SKPath CreateTrianglePath(SKRect rect)
    {
        var path = new SKPath();
        path.MoveTo(rect.MidX, rect.Top);
        path.LineTo(rect.Right, rect.Bottom);
        path.LineTo(rect.Left, rect.Bottom);
        path.Close();
        return path;
    }

    public static SKPath CreateDiamondPath(SKRect rect)
    {
        var path = new SKPath();
        path.MoveTo(rect.MidX, rect.Top);
        path.LineTo(rect.Right, rect.MidY);
        path.LineTo(rect.MidX, rect.Bottom);
        path.LineTo(rect.Left, rect.MidY);
        path.Close();
        return path;
    }

    public static SKPath CreateArrowPath(SKRect rect, float headRatio = 0.3f)
    {
        float headWidth = rect.Width * headRatio;
        float shaftHeight = rect.Height * 0.4f;
        var path = new SKPath();
        path.MoveTo(rect.Left, rect.MidY - shaftHeight / 2f);
        path.LineTo(rect.Right - headWidth, rect.MidY - shaftHeight / 2f);
        path.LineTo(rect.Right - headWidth, rect.Top);
        path.LineTo(rect.Right, rect.MidY);
        path.LineTo(rect.Right - headWidth, rect.Bottom);
        path.LineTo(rect.Right - headWidth, rect.MidY + shaftHeight / 2f);
        path.LineTo(rect.Left, rect.MidY + shaftHeight / 2f);
        path.Close();
        return path;
    }

    public static SKPath CreateDoubleArrowPath(SKRect rect, float headRatio = 0.2f)
    {
        float headWidth = rect.Width * headRatio;
        float shaftHeight = rect.Height * 0.3f;
        var path = new SKPath();
        path.MoveTo(rect.Left, rect.MidY);
        path.LineTo(rect.Left + headWidth, rect.Top);
        path.LineTo(rect.Left + headWidth, rect.MidY - shaftHeight / 2f);
        path.LineTo(rect.Right - headWidth, rect.MidY - shaftHeight / 2f);
        path.LineTo(rect.Right - headWidth, rect.Top);
        path.LineTo(rect.Right, rect.MidY);
        path.LineTo(rect.Right - headWidth, rect.Bottom);
        path.LineTo(rect.Right - headWidth, rect.MidY + shaftHeight / 2f);
        path.LineTo(rect.Left + headWidth, rect.MidY + shaftHeight / 2f);
        path.LineTo(rect.Left + headWidth, rect.Bottom);
        path.Close();
        return path;
    }

    public static SKPath CreatePolygonPath(SKPoint[] vertices)
    {
        var path = new SKPath();
        if (vertices.Length == 0) return path;
        path.MoveTo(vertices[0]);
        for (int i = 1; i < vertices.Length; i++)
            path.LineTo(vertices[i]);
        path.Close();
        return path;
    }

    public static SKPath CreateStarPath(int points, float outerRadius, float innerRadius, SKPoint center)
    {
        return CreatePolygonPath(GenerateStar(points, outerRadius, innerRadius, center));
    }

    public static float NormalizeAngle(float radians)
    {
        while (radians > MathF.PI) radians -= 2f * MathF.PI;
        while (radians < -MathF.PI) radians += 2f * MathF.PI;
        return radians;
    }

    public static SKRect MakeRect(SKPoint a, SKPoint b)
    {
        float left = MathF.Min(a.X, b.X);
        float top = MathF.Min(a.Y, b.Y);
        float right = MathF.Max(a.X, b.X);
        float bottom = MathF.Max(a.Y, b.Y);
        return new SKRect(left, top, right, bottom);
    }

    public static SKPoint SnapToGrid(SKPoint point, float gridSize)
    {
        return new SKPoint(
            MathF.Round(point.X / gridSize) * gridSize,
            MathF.Round(point.Y / gridSize) * gridSize);
    }

    public static bool IsApproximatelyRectangular(SKPoint[] points, float tolerance)
    {
        if (points.Length < 4) return false;
        var hull = ConvexHull(points);
        if (hull.Length != 4) return false;
        for (int i = 0; i < 4; i++)
        {
            SKPoint a = hull[i];
            SKPoint b = hull[(i + 1) % 4];
            SKPoint c = hull[(i + 2) % 4];
            float angle = MathF.Abs(AngleBetweenPoints(a, b, c));
            float deg = angle * (180f / MathF.PI);
            if (MathF.Abs(deg - 90f) > tolerance) return false;
        }
        return true;
    }

    public static bool IsApproximatelyCircular(SKPoint[] points, float tolerance)
    {
        if (points.Length < 5) return false;
        SKPoint centroid = GetCentroid(points);
        float avgRadius = 0f;
        for (int i = 0; i < points.Length; i++)
            avgRadius += Distance(points[i], centroid);
        avgRadius /= points.Length;
        for (int i = 0; i < points.Length; i++)
        {
            float r = Distance(points[i], centroid);
            if (MathF.Abs(r - avgRadius) / avgRadius > tolerance) return false;
        }
        return true;
    }

    public static bool IsApproximatelyLinear(SKPoint[] points, float tolerance)
    {
        if (points.Length < 2) return false;
        for (int i = 2; i < points.Length; i++)
        {
            float d = DistanceToLine(points[i], points[0], points[points.Length - 1]);
            if (d > tolerance) return false;
        }
        return true;
    }

    public static SKPoint[] ConvexHull(SKPoint[] points)
    {
        if (points.Length <= 3) return points;
        var sorted = points.OrderBy(p => p.X).ThenBy(p => p.Y).ToArray();
        var hull = new List<SKPoint>();
        foreach (var p in sorted)
        {
            while (hull.Count >= 2 && Cross(hull[^2], hull[^1], p) <= 0)
                hull.RemoveAt(hull.Count - 1);
            hull.Add(p);
        }
        int lowerCount = hull.Count;
        for (int i = sorted.Length - 2; i >= 0; i--)
        {
            while (hull.Count > lowerCount && Cross(hull[^2], hull[^1], sorted[i]) <= 0)
                hull.RemoveAt(hull.Count - 1);
            hull.Add(sorted[i]);
        }
        hull.RemoveAt(hull.Count - 1);
        return hull.ToArray();
    }

    private static float Cross(SKPoint o, SKPoint a, SKPoint b)
    {
        return (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);
    }

    public static SKPoint Midpoint(SKPoint a, SKPoint b)
    {
        return new SKPoint((a.X + b.X) / 2f, (a.Y + b.Y) / 2f);
    }

    public static SKRect Union(SKRect a, SKRect b)
    {
        return SKRect.Union(a, b);
    }

    public static SKRect Intersect(SKRect a, SKRect b)
    {
        return SKRect.Intersect(a, b);
    }

    public static bool RectsIntersect(SKRect a, SKRect b)
    {
        return a.IntersectsWith(b);
    }

    public static float Clamp(float value, float min, float max)
    {
        return Math.Clamp(value, min, max);
    }
}
