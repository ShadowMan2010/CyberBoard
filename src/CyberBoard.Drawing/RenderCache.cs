using SkiaSharp;

namespace CyberBoard.Drawing;

public class RenderCache
{
    private readonly Dictionary<string, SKBitmap> _bitmapCache = new();
    private readonly Dictionary<string, SKImage> _imageCache = new();
    private readonly Dictionary<string, RenderCacheEntry> _entries = new();
    private readonly Dictionary<string, SKPicture> _pictureCache = new();
    private SKBitmap? _offscreenBuffer;
    private bool _dirty = true;
    private SKRect _dirtyRect = SKRect.Empty;

    public bool IsDirty => _dirty;
    public SKRect DirtyRect => _dirtyRect;

    public void MarkDirty(SKRect rect)
    {
        _dirty = true;
        if (_dirtyRect.IsEmpty)
            _dirtyRect = rect;
        else
            _dirtyRect = SKRect.Union(_dirtyRect, rect);
    }

    public void MarkAllDirty()
    {
        _dirty = true;
        _dirtyRect = new SKRect(float.MinValue, float.MinValue, float.MaxValue, float.MaxValue);
    }

    public void ClearDirty()
    {
        _dirty = false;
        _dirtyRect = SKRect.Empty;
    }

    public bool IsObjectVisible(SKRect objectBounds, SKRect viewport)
    {
        return objectBounds.IntersectsWith(viewport);
    }

    public bool IsObjectVisible(SKRect objectBounds, SKMatrix transform, SKRect viewport)
    {
        var mapped = transform.MapRect(objectBounds);
        return mapped.IntersectsWith(viewport);
    }

    public void CacheBitmap(string id, SKBitmap bitmap)
    {
        if (_bitmapCache.TryGetValue(id, out var old))
            old.Dispose();
        _bitmapCache[id] = bitmap;
    }

    public bool TryGetBitmap(string id, out SKBitmap? bitmap)
    {
        return _bitmapCache.TryGetValue(id, out bitmap);
    }

    public void CacheImage(string id, SKImage image)
    {
        if (_imageCache.TryGetValue(id, out var old))
            old.Dispose();
        _imageCache[id] = image;
    }

    public bool TryGetImage(string id, out SKImage? image)
    {
        return _imageCache.TryGetValue(id, out image);
    }

    public void CachePicture(string id, SKPicture picture)
    {
        if (_pictureCache.TryGetValue(id, out var old))
            old.Dispose();
        _pictureCache[id] = picture;
    }

    public bool TryGetPicture(string id, out SKPicture? picture)
    {
        return _pictureCache.TryGetValue(id, out picture);
    }

    public void SetEntry(string id, RenderCacheEntry entry)
    {
        _entries[id] = entry;
    }

    public bool TryGetEntry(string id, out RenderCacheEntry? entry)
    {
        return _entries.TryGetValue(id, out entry);
    }

    public SKBitmap GetOrCreateOffscreenBuffer(int width, int height)
    {
        if (_offscreenBuffer == null || _offscreenBuffer.Width < width || _offscreenBuffer.Height < height)
        {
            _offscreenBuffer?.Dispose();
            _offscreenBuffer = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        }
        return _offscreenBuffer;
    }

    public SKSurface CreateSurface(int width, int height)
    {
        var bitmap = GetOrCreateOffscreenBuffer(width, height);
        return SKSurface.Create(bitmap.Info);
    }

    public void InvalidateObject(string id)
    {
        if (_entries.TryGetValue(id, out var entry))
            entry.IsValid = false;
    }

    public void Remove(string id)
    {
        if (_bitmapCache.TryGetValue(id, out var bitmap))
        {
            bitmap.Dispose();
            _bitmapCache.Remove(id);
        }
        if (_imageCache.TryGetValue(id, out var image))
        {
            image.Dispose();
            _imageCache.Remove(id);
        }
        if (_pictureCache.TryGetValue(id, out var picture))
        {
            picture.Dispose();
            _pictureCache.Remove(id);
        }
        _entries.Remove(id);
    }

    public void Clear()
    {
        foreach (var kv in _bitmapCache) kv.Value.Dispose();
        foreach (var kv in _imageCache) kv.Value.Dispose();
        foreach (var kv in _pictureCache) kv.Value.Dispose();
        _bitmapCache.Clear();
        _imageCache.Clear();
        _pictureCache.Clear();
        _entries.Clear();
    }

    public void Dispose()
    {
        Clear();
        _offscreenBuffer?.Dispose();
        _offscreenBuffer = null;
    }
}

public class RenderCacheEntry
{
    public string Id { get; set; } = string.Empty;
    public SKRect Bounds { get; set; } = SKRect.Empty;
    public bool IsValid { get; set; } = true;
    public int ZOrder { get; set; }
    public SKMatrix Transform { get; set; } = SKMatrix.Identity;
    public DateTime LastRendered { get; set; }
    public SKBitmap? CachedBitmap { get; set; }

    public void Invalidate()
    {
        IsValid = false;
    }

    public void MarkRendered()
    {
        IsValid = true;
        LastRendered = DateTime.UtcNow;
    }
}
