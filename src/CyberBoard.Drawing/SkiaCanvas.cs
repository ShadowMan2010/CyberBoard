using CyberBoard.Core.Enums;
using SkiaSharp;

namespace CyberBoard.Drawing;

public class SkiaCanvas : IDisposable
{
    private SKSurface? _surface;
    private SKCanvas? _canvas;
    private GRContext? _grContext;
    private SKBitmap? _cpuBitmap;
    private SKPaint? _clearPaint;
    private SKMatrix _transform = SKMatrix.Identity;
    private float _zoom = 1f;
    private float _panX;
    private float _panY;
    private float _rotation;
    private SKRect _viewport;
    private readonly BackgroundRenderer _backgroundRenderer = new();
    private readonly StrokeRenderer _strokeRenderer = new();
    private readonly ShapeRenderer _shapeRenderer = new();
    private readonly SelectionRenderer _selectionRenderer = new();
    private readonly SpotlightRenderer _spotlightRenderer = new();
    private readonly ScreenCoverRenderer _screenCoverRenderer = new();
    private readonly MagnifierRenderer _magnifierRenderer = new();
    private readonly TextRenderer _textRenderer = new();
    private readonly ImageRenderer _imageRenderer = new();
    private readonly RenderCache _renderCache = new();
    private bool _disposed;
    private bool _gpuAvailable;

    public BackgroundRenderer Background => _backgroundRenderer;
    public StrokeRenderer Strokes => _strokeRenderer;
    public ShapeRenderer Shapes => _shapeRenderer;
    public SelectionRenderer Selection => _selectionRenderer;
    public SpotlightRenderer Spotlight => _spotlightRenderer;
    public ScreenCoverRenderer ScreenCover => _screenCoverRenderer;
    public MagnifierRenderer Magnifier => _magnifierRenderer;
    public TextRenderer Text => _textRenderer;
    public ImageRenderer Images => _imageRenderer;
    public RenderCache Cache => _renderCache;
    public float Zoom => _zoom;
    public float PanX => _panX;
    public float PanY => _panY;
    public float Rotation => _rotation;
    public SKMatrix CurrentTransform => _transform;
    public SKRect Viewport => _viewport;
    public bool IsGpuAccelerated => _gpuAvailable && _grContext != null;

    public bool Initialize(int width, int height)
    {
        Dispose();

        try
        {
            var backendContext = GRGlInterface.Create();
            _grContext = GRContext.CreateGl(backendContext);
            if (_grContext != null)
            {
                var renderTarget = new GRBackendRenderTarget(width, height, 0, 8, new GRGlFramebufferInfo(0, 0x8058));
                _surface = SKSurface.Create(_grContext, renderTarget, GRSurfaceOrigin.BottomLeft, SKColorType.Rgba8888);
                if (_surface != null)
                {
                    _gpuAvailable = true;
                    _canvas = _surface.Canvas;
                    _clearPaint = new SKPaint { Color = ColorHelper.DarkBg };
                    return true;
                }
            }
        }
        catch
        {
            _grContext?.Dispose();
            _grContext = null;
        }

        _cpuBitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        _surface = SKSurface.Create(_cpuBitmap.Info);
        _canvas = _surface?.Canvas;
        _gpuAvailable = false;
        _clearPaint = new SKPaint { Color = ColorHelper.DarkBg };
        return _surface != null;
    }

    public void Resize(int width, int height)
    {
        if (_gpuAvailable && _grContext != null)
        {
            try
            {
                var renderTarget = new GRBackendRenderTarget(width, height, 0, 8, new GRGlFramebufferInfo(0, 0x8058));
                _surface?.Dispose();
                _surface = SKSurface.Create(_grContext, renderTarget, GRSurfaceOrigin.BottomLeft, SKColorType.Rgba8888);
                _canvas = _surface?.Canvas;
                _viewport = new SKRect(0, 0, width, height);
                return;
            }
            catch
            {
                _gpuAvailable = false;
            }
        }

        _cpuBitmap?.Dispose();
        _cpuBitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        _surface?.Dispose();
        _surface = SKSurface.Create(_cpuBitmap.Info);
        _canvas = _surface?.Canvas;
        _viewport = new SKRect(0, 0, width, height);
    }

    public SKBitmap? GetBitmap()
    {
        if (_cpuBitmap != null) return _cpuBitmap;
        if (_surface == null) return null;
        using var image = _surface.Snapshot();
        return SKBitmap.FromImage(image);
    }

    public SKImage? Snapshot()
    {
        return _surface?.Snapshot();
    }

    public void BeginFrame(SKColor? clearColor = null)
    {
        if (_canvas == null) return;
        _canvas.Clear(clearColor ?? ColorHelper.DarkBg);
    }

    public void EndFrame()
    {
        if (_gpuAvailable && _grContext != null)
            _grContext.Flush();
        _renderCache.ClearDirty();
    }

    public void RenderBackground(BackgroundType type)
    {
        if (_canvas == null) return;
        _backgroundRenderer.Render(_canvas, _viewport, type);
    }

    public void RenderStroke(SKPoint[] points, float[]? pressures, StrokeStyle style, float width, SKColor color)
    {
        if (_canvas == null || points.Length < 2) return;

        _canvas.Save();
        ApplyTransform();

        _strokeRenderer.Render(_canvas, points, pressures, style, width, color);

        _canvas.Restore();
    }

    public void RenderShape(ShapeTools shapeType, SKRect bounds, ShapeRenderOptions options)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyTransform();

        _shapeRenderer.Render(_canvas, shapeType, bounds, options);

        _canvas.Restore();
    }

    public void RenderText(string text, SKPoint position, TextRenderOptions options)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyTransform();

        _textRenderer.Render(_canvas, text, position, options);

        _canvas.Restore();
    }

    public void RenderTextInBounds(string text, SKRect bounds, TextRenderOptions options)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyTransform();

        _textRenderer.Render(_canvas, text, bounds, options);

        _canvas.Restore();
    }

    public void RenderImage(SKImage image, SKRect destRect, ImageRenderOptions options)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyTransform();

        _imageRenderer.Render(_canvas, image, destRect, options);

        _canvas.Restore();
    }

    public void RenderImage(SKBitmap bitmap, SKRect destRect, ImageRenderOptions options)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyTransform();

        _imageRenderer.Render(_canvas, bitmap, destRect, options);

        _canvas.Restore();
    }

    public void RenderSelection(SKRect bounds, SelectionRenderMode mode)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyTransform();

        _selectionRenderer.Render(_canvas, bounds, _rotation, mode);

        _canvas.Restore();
    }

    public void RenderSpotlightCircle(SKPoint center, float radius)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyInverseTransform();

        _spotlightRenderer.RenderCircle(_canvas, _viewport, ScreenToWorld(center), radius / _zoom);

        _canvas.Restore();
    }

    public void RenderSpotlightRect(SKRect rect)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyInverseTransform();

        _spotlightRenderer.RenderRect(_canvas, _viewport, ScreenToWorldRect(rect));

        _canvas.Restore();
    }

    public void RenderScreenCover()
    {
        if (_canvas == null) return;
        _screenCoverRenderer.Render(_canvas, _viewport);
    }

    public void RenderMagnifier(SKPoint center, SKSurface sourceSurface)
    {
        if (_canvas == null) return;

        _canvas.Save();
        ApplyInverseTransform();

        var worldCenter = ScreenToWorld(center);
        _magnifierRenderer.Render(_canvas, worldCenter, sourceSurface, _viewport);

        _canvas.Restore();
    }

    public void RenderLayerBlend(SKAction renderAction, SKBlendMode blendMode, float opacity)
    {
        if (_canvas == null || renderAction == null) return;

        _canvas.Save();
        using var paint = new SKPaint { BlendMode = blendMode, ColorFilter = SKColorFilter.CreateBlendMode(new SKColor(255, 255, 255, (byte)(opacity * 255)), SKBlendMode.SrcIn) };
        _canvas.SaveLayer(paint);
        renderAction();
        _canvas.Restore();
        _canvas.Restore();
    }

    public void SetZoom(float zoom)
    {
        _zoom = Math.Clamp(zoom, 0.05f, 50f);
        UpdateTransform();
    }

    public void ZoomAt(SKPoint screenPoint, float zoomDelta)
    {
        var worldBefore = ScreenToWorld(screenPoint);
        _zoom = Math.Clamp(_zoom * zoomDelta, 0.05f, 50f);
        var worldAfter = ScreenToWorld(screenPoint);
        _panX += worldAfter.X - worldBefore.X;
        _panY += worldAfter.Y - worldBefore.Y;
        UpdateTransform();
    }

    public void SetPan(float x, float y)
    {
        _panX = x;
        _panY = y;
        UpdateTransform();
    }

    public void Pan(float dx, float dy)
    {
        _panX += dx;
        _panY += dy;
        UpdateTransform();
    }

    public void SetRotation(float radians)
    {
        _rotation = radians;
        UpdateTransform();
    }

    public void Rotate(float deltaRadians)
    {
        _rotation += deltaRadians;
        UpdateTransform();
    }

    public SKPoint ScreenToWorld(SKPoint screenPoint)
    {
        var inverse = _transform;
        if (inverse.TryInvert(out var inv))
            return inv.MapPoint(screenPoint);
        return screenPoint;
    }

    public SKPoint WorldToScreen(SKPoint worldPoint)
    {
        return _transform.MapPoint(worldPoint);
    }

    public SKRect ScreenToWorldRect(SKRect screenRect)
    {
        var inverse = _transform;
        if (inverse.TryInvert(out var inv))
            return inv.MapRect(screenRect);
        return screenRect;
    }

    public SKRect WorldToScreenRect(SKRect worldRect)
    {
        return _transform.MapRect(worldRect);
    }

    public SKPoint ScreenToWorld(float x, float y)
    {
        return ScreenToWorld(new SKPoint(x, y));
    }

    public SKRect GetVisibleWorldRect()
    {
        return ScreenToWorldRect(_viewport);
    }

    public void ClearCache()
    {
        _renderCache.Clear();
    }

    private void UpdateTransform()
    {
        var translate = SKMatrix.CreateTranslation(_panX, _panY);
        var scale = SKMatrix.CreateScale(_zoom, _zoom);
        var rotation = SKMatrix.CreateRotation(_rotation);

        _transform = translate;
        _transform = _transform.PostConcat(scale);
        _transform = _transform.PostConcat(rotation);
    }

    private void ApplyTransform()
    {
        if (_canvas == null) return;
        _canvas.SetMatrix(_transform);
    }

    private void ApplyInverseTransform()
    {
        if (_canvas == null) return;
        if (_transform.TryInvert(out var inverse))
            _canvas.SetMatrix(inverse);
        else
            _canvas.ResetMatrix();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _clearPaint?.Dispose();
        _surface?.Dispose();
        _grContext?.Dispose();
        _cpuBitmap?.Dispose();
        _renderCache.Dispose();

        _clearPaint = null;
        _surface = null;
        _grContext = null;
        _cpuBitmap = null;
        _canvas = null;
    }
}

public delegate void SKAction();
