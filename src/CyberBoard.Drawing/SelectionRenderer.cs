using SkiaSharp;

namespace CyberBoard.Drawing;

public class SelectionRenderer
{
    private float _animationPhase;
    private readonly float _dashLength = 8f;
    private readonly float _gapLength = 5f;
    private readonly float _handleSize = 8f;
    private readonly float _rotationHandleOffset = 24f;
    private readonly float _rotationHandleRadius = 5f;

    public SKColor SelectionColor { get; set; } = ColorHelper.NeonCyan;
    public float BorderWidth { get; set; } = 1.5f;
    public float AnimationSpeed { get; set; } = 0.05f;

    public void UpdateAnimation(float deltaTime)
    {
        _animationPhase += AnimationSpeed * deltaTime;
        if (_animationPhase > 1000f) _animationPhase -= 1000f;
    }

    public void Render(SKCanvas canvas, SKRect bounds, float rotation, SelectionRenderMode mode)
    {
        canvas.Save();

        if (rotation != 0f)
        {
            var center = new SKPoint(bounds.MidX, bounds.MidY);
            canvas.RotateDegrees(rotation * (180f / MathF.PI), center.X, center.Y);
        }

        RenderBorder(canvas, bounds);

        if (mode == SelectionRenderMode.Full)
        {
            RenderScaleHandles(canvas, bounds);
            RenderRotationHandle(canvas, bounds);
        }

        canvas.Restore();
    }

    public void Render(SKCanvas canvas, SKRect bounds, SelectionRenderMode mode)
    {
        Render(canvas, bounds, 0f, mode);
    }

    private void RenderBorder(SKCanvas canvas, SKRect bounds)
    {
        using var paint = new SKPaint
        {
            Color = SelectionColor,
            StrokeWidth = BorderWidth,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        var effect = SKPathEffect.CreateDash(new float[] { _dashLength, _gapLength }, _animationPhase * 50f);
        paint.PathEffect = effect;

        var rect = GeometryHelper.InflateRect(bounds, 2f);
        canvas.DrawRect(rect, paint);
    }

    private void RenderScaleHandles(SKCanvas canvas, SKRect bounds)
    {
        using var fillPaint = new SKPaint
        {
            Color = SelectionColor,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        using var strokePaint = new SKPaint
        {
            Color = ColorHelper.DarkBg,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.5f,
            IsAntialias = true
        };

        float hs = _handleSize / 2f;
        var corners = new SKPoint[]
        {
            new(bounds.Left, bounds.Top),
            new(bounds.MidX, bounds.Top),
            new(bounds.Right, bounds.Top),
            new(bounds.Right, bounds.MidY),
            new(bounds.Right, bounds.Bottom),
            new(bounds.MidX, bounds.Bottom),
            new(bounds.Left, bounds.Bottom),
            new(bounds.Left, bounds.MidY)
        };

        foreach (var corner in corners)
        {
            var handleRect = new SKRect(corner.X - hs, corner.Y - hs, corner.X + hs, corner.Y + hs);
            canvas.DrawRect(handleRect, fillPaint);
            canvas.DrawRect(handleRect, strokePaint);
        }
    }

    private void RenderRotationHandle(SKCanvas canvas, SKRect bounds)
    {
        float handleY = bounds.Top - _rotationHandleOffset;
        float handleX = bounds.MidX;

        using var linePaint = new SKPaint
        {
            Color = SelectionColor,
            StrokeWidth = BorderWidth,
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawLine(bounds.MidX, bounds.Top, handleX, handleY, linePaint);

        using var circlePaint = new SKPaint
        {
            Color = SelectionColor,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawCircle(handleX, handleY, _rotationHandleRadius, circlePaint);

        using var borderPaint = new SKPaint
        {
            Color = ColorHelper.DarkBg,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.5f,
            IsAntialias = true
        };
        canvas.DrawCircle(handleX, handleY, _rotationHandleRadius, borderPaint);
    }

    public bool IsOverScaleHandle(SKPoint point, SKRect bounds)
    {
        float hs = _handleSize / 2f;
        var handles = new SKPoint[]
        {
            new(bounds.Left, bounds.Top),
            new(bounds.MidX, bounds.Top),
            new(bounds.Right, bounds.Top),
            new(bounds.Right, bounds.MidY),
            new(bounds.Right, bounds.Bottom),
            new(bounds.MidX, bounds.Bottom),
            new(bounds.Left, bounds.Bottom),
            new(bounds.Left, bounds.MidY)
        };
        foreach (var h in handles)
        {
            if (GeometryHelper.Distance(point, h) <= hs + 2f)
                return true;
        }
        return false;
    }

    public bool IsOverRotationHandle(SKPoint point, SKRect bounds)
    {
        float handleY = bounds.Top - _rotationHandleOffset;
        var center = new SKPoint(bounds.MidX, handleY);
        return GeometryHelper.Distance(point, center) <= _rotationHandleRadius + 4f;
    }

    public int GetScaleHandleIndex(SKPoint point, SKRect bounds)
    {
        float hs = _handleSize / 2f;
        var handles = new SKPoint[]
        {
            new(bounds.Left, bounds.Top),
            new(bounds.MidX, bounds.Top),
            new(bounds.Right, bounds.Top),
            new(bounds.Right, bounds.MidY),
            new(bounds.Right, bounds.Bottom),
            new(bounds.MidX, bounds.Bottom),
            new(bounds.Left, bounds.Bottom),
            new(bounds.Left, bounds.MidY)
        };
        for (int i = 0; i < handles.Length; i++)
        {
            if (GeometryHelper.Distance(point, handles[i]) <= hs + 2f)
                return i;
        }
        return -1;
    }

    public void RenderMultiSelection(SKCanvas canvas, SKRect[] bounds)
    {
        if (bounds.Length == 0) return;
        var union = bounds[0];
        for (int i = 1; i < bounds.Length; i++)
            union = SKRect.Union(union, bounds[i]);

        Render(canvas, union, SelectionRenderMode.Simple);
    }

    public void RenderHoverHighlight(SKCanvas canvas, SKRect bounds)
    {
        using var paint = new SKPaint
        {
            Color = ColorHelper.WithAlpha(SelectionColor, 0.15f),
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
        canvas.DrawRect(GeometryHelper.InflateRect(bounds, 4f), paint);
    }
}

public enum SelectionRenderMode
{
    Simple,
    Full
}
