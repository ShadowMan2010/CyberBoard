using SkiaSharp;

namespace CyberBoard.Drawing;

public class ImageRenderer
{
    public void Render(SKCanvas canvas, SKImage image, SKRect destRect, ImageRenderOptions options)
    {
        if (image == null) return;

        canvas.Save();

        if (options.Rotation != 0f)
        {
            var center = new SKPoint(destRect.MidX, destRect.MidY);
            canvas.RotateDegrees(options.Rotation * (180f / MathF.PI), center.X, center.Y);
        }

        if (options.Opacity < 1f)
        {
            using var paint = new SKPaint
            {
                ColorFilter = SKColorFilter.CreateBlendMode(
                    new SKColor(255, 255, 255, (byte)(options.Opacity * 255)),
                    SKBlendMode.DstIn)
            };
            canvas.DrawImage(image, image.Info.Rect, destRect, paint);
        }
        else
        {
            canvas.DrawImage(image, image.Info.Rect, destRect);
        }

        if (options.ShowBorder)
        {
            using var borderPaint = new SKPaint
            {
                Color = options.BorderColor,
                StrokeWidth = options.BorderWidth,
                Style = SKPaintStyle.Stroke,
                IsAntialias = true
            };
            canvas.DrawRect(destRect, borderPaint);
        }

        canvas.Restore();
    }

    public void Render(SKCanvas canvas, SKBitmap bitmap, SKRect destRect, ImageRenderOptions options)
    {
        if (bitmap == null) return;
        using var image = SKImage.FromBitmap(bitmap);
        Render(canvas, image, destRect, options);
    }

    public void RenderOriginalSize(SKCanvas canvas, SKImage image, SKPoint position, ImageRenderOptions options)
    {
        if (image == null) return;
        var destRect = new SKRect(position.X, position.Y,
            position.X + image.Width, position.Y + image.Height);
        Render(canvas, image, destRect, options);
    }

    public void RenderFitToRect(SKCanvas canvas, SKImage image, SKRect bounds, ImageRenderOptions options)
    {
        if (image == null) return;
        var destRect = ScaleToFit(image.Width, image.Height, bounds);
        Render(canvas, image, destRect, options);
    }

    public void RenderWithCornerRadius(SKCanvas canvas, SKImage image, SKRect destRect, float cornerRadius, ImageRenderOptions options)
    {
        if (image == null) return;

        canvas.Save();
        using var clipPath = new SKPath();
        clipPath.AddRoundRect(destRect, cornerRadius, cornerRadius);
        canvas.ClipPath(clipPath);

        canvas.DrawImage(image, image.Info.Rect, destRect);

        if (options.ShowBorder)
        {
            using var borderPaint = new SKPaint
            {
                Color = options.BorderColor,
                StrokeWidth = options.BorderWidth,
                Style = SKPaintStyle.Stroke,
                IsAntialias = true
            };
            canvas.DrawRoundRect(destRect, cornerRadius, cornerRadius, borderPaint);
        }

        canvas.Restore();
    }

    public void RenderMirrored(SKCanvas canvas, SKImage image, SKRect destRect, bool horizontal, bool vertical, ImageRenderOptions options)
    {
        if (image == null) return;

        canvas.Save();

        float scaleX = horizontal ? -1f : 1f;
        float scaleY = vertical ? -1f : 1f;

        canvas.Translate(destRect.MidX, destRect.MidY);
        canvas.Scale(scaleX, scaleY);
        canvas.Translate(-destRect.MidX, -destRect.MidY);

        canvas.DrawImage(image, image.Info.Rect, destRect);
        canvas.Restore();
    }

    public void RenderTiled(SKCanvas canvas, SKImage image, SKRect bounds, float tileScale, ImageRenderOptions options)
    {
        if (image == null) return;

        float tileW = image.Width * tileScale;
        float tileH = image.Height * tileScale;
        var srcRect = new SKRect(0, 0, image.Width, image.Height);
        var tileRect = new SKRect(0, 0, tileW, tileH);

        for (float y = bounds.Top; y < bounds.Bottom; y += tileH)
        {
            for (float x = bounds.Left; x < bounds.Right; x += tileW)
            {
                tileRect.Location = new SKPoint(x, y);
                canvas.DrawImage(image, srcRect, tileRect);
            }
        }
    }

    public SKRect ScaleToFit(float imageWidth, float imageHeight, SKRect targetRect)
    {
        float scaleX = targetRect.Width / imageWidth;
        float scaleY = targetRect.Height / imageHeight;
        float scale = MathF.Min(scaleX, scaleY);

        float scaledW = imageWidth * scale;
        float scaledH = imageHeight * scale;
        float x = targetRect.MidX - scaledW / 2f;
        float y = targetRect.MidY - scaledH / 2f;

        return new SKRect(x, y, x + scaledW, y + scaledH);
    }

    public SKRect ScaleToFill(float imageWidth, float imageHeight, SKRect targetRect)
    {
        float scaleX = targetRect.Width / imageWidth;
        float scaleY = targetRect.Height / imageHeight;
        float scale = MathF.Max(scaleX, scaleY);

        float scaledW = imageWidth * scale;
        float scaledH = imageHeight * scale;
        float x = targetRect.MidX - scaledW / 2f;
        float y = targetRect.MidY - scaledH / 2f;

        return new SKRect(x, y, x + scaledW, y + scaledH);
    }

    public SKBitmap? LoadImage(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            return SKBitmap.Decode(path);
        }
        catch
        {
            return null;
        }
    }

    public SKImage? LoadImageAsSKImage(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            using var bitmap = SKBitmap.Decode(path);
            return bitmap != null ? SKImage.FromBitmap(bitmap) : null;
        }
        catch
        {
            return null;
        }
    }
}

public class ImageRenderOptions
{
    public float Rotation { get; set; }
    public float Opacity { get; set; } = 1f;
    public bool ShowBorder { get; set; }
    public SKColor BorderColor { get; set; } = ColorHelper.GridLineLight;
    public float BorderWidth { get; set; } = 1f;
}
