using SkiaSharp;

namespace CyberBoard.Storage;

public class ImageExporter
{
    public int Dpi { get; set; } = 96;
    public bool TransparentBackground { get; set; }
    public ImageExportFormat Format { get; set; } = ImageExportFormat.Png;

    public async Task ExportPageAsync(Core.Models.Page page, string outputPath, CancellationToken ct = default)
    {
        var scale = Dpi / 96.0;
        var width = (int)(page.Width * scale);
        var height = (int)(page.Height * scale);

        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKImageInfo.PlatformColorType, SKAlphaType.Premul));
        var canvas = surface.Canvas;
        canvas.Scale((float)scale);

        RenderPageBackground(canvas, page);
        RenderPageContent(canvas, page);

        using var image = surface.Snapshot();
        var encoded = EncodeImage(image);
        await File.WriteAllBytesAsync(outputPath, encoded, ct);
    }

    public async Task ExportPagesAsync(IEnumerable<Core.Models.Page> pages, string outputDirectory, CancellationToken ct = default)
    {
        Directory.CreateDirectory(outputDirectory);

        var index = 0;
        foreach (var page in pages)
        {
            ct.ThrowIfCancellationRequested();
            var ext = Format switch
            {
                ImageExportFormat.Png => "png",
                ImageExportFormat.Jpeg => "jpg",
                ImageExportFormat.Webp => "webp",
                _ => "png"
            };
            var fileName = $"{page.Id}_{index}.{ext}";
            var outputPath = Path.Combine(outputDirectory, fileName);
            await ExportPageAsync(page, outputPath, ct);
            index++;
        }
    }

    public async Task ExportNotebookAsync(Core.Models.Notebook notebook, string outputDirectory, CancellationToken ct = default)
    {
        await ExportPagesAsync(notebook.Pages, outputDirectory, ct);
    }

    public byte[] RenderPageToBytes(Core.Models.Page page)
    {
        var scale = Dpi / 96.0;
        var width = (int)(page.Width * scale);
        var height = (int)(page.Height * scale);

        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKImageInfo.PlatformColorType, SKAlphaType.Premul));
        var canvas = surface.Canvas;
        canvas.Scale((float)scale);

        RenderPageBackground(canvas, page);
        RenderPageContent(canvas, page);

        using var image = surface.Snapshot();
        return EncodeImage(image);
    }

    private void RenderPageBackground(SKCanvas canvas, Core.Models.Page page)
    {
        if (TransparentBackground)
        {
            canvas.Clear(SKColors.Transparent);
            return;
        }

        if (!string.IsNullOrEmpty(page.BackgroundColor) && SKColor.TryParse(page.BackgroundColor, out var bgColor))
        {
            canvas.Clear(bgColor);
        }
        else
        {
            canvas.Clear(new SKColor(26, 26, 46));
        }

        if (!string.IsNullOrEmpty(page.BackgroundImagePath) && File.Exists(page.BackgroundImagePath))
        {
            using var bgImage = SKBitmap.Decode(page.BackgroundImagePath);
            if (bgImage is not null)
            {
                canvas.DrawBitmap(bgImage, new SKRect(0, 0, (float)page.Width, (float)page.Height));
            }
        }
    }

    private void RenderPageContent(SKCanvas canvas, Core.Models.Page page)
    {
        foreach (var layer in page.Layers.Where(l => l.IsVisible))
        {
            using var opacityPaint = new SKPaint { Color = new SKColor(255, 255, 255, (byte)(layer.Opacity * 255)) };
            canvas.SaveLayer(opacityPaint);

            foreach (var obj in layer.Objects.Where(o => o.IsVisible))
            {
                switch (obj)
                {
                    case Core.Models.Shape shape:
                        RenderShape(canvas, shape);
                        break;
                    case Core.Models.TextBlock text:
                        RenderTextBlock(canvas, text);
                        break;
                }
            }

            canvas.Restore();
        }
    }

    private void RenderStroke(SKCanvas canvas, Core.Models.Stroke stroke)
    {
        if (stroke.Points.Count < 2) return;

        using var paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            IsAntialias = true
        };

        if (SKColor.TryParse(stroke.Color, out var color))
            paint.Color = color;
        else
            paint.Color = SKColors.White;

        paint.StrokeWidth = (float)stroke.Thickness;
        paint.Color = paint.Color.WithAlpha((byte)(stroke.Opacity * 255));

        using var path = new SKPath();
        var first = stroke.Points[0];
        path.MoveTo((float)first.X, (float)first.Y);

        for (int i = 1; i < stroke.Points.Count; i++)
        {
            var pt = stroke.Points[i];
            path.LineTo((float)pt.X, (float)pt.Y);
        }

        canvas.DrawPath(path, paint);
    }

    private void RenderShape(SKCanvas canvas, Core.Models.Shape shape)
    {
        using var paint = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };

        if (shape.Stroke is not null)
        {
            if (SKColor.TryParse(shape.Stroke.Color, out var strokeColor))
                paint.Color = strokeColor;
            else
                paint.Color = SKColors.White;

            paint.StrokeWidth = (float)shape.Stroke.Thickness;
            paint.Color = paint.Color.WithAlpha((byte)(shape.Stroke.Opacity * 255));
        }
        else
        {
            paint.Color = SKColors.White;
            paint.StrokeWidth = 2f;
        }

        var rect = new SKRect(
            (float)shape.X,
            (float)shape.Y,
            (float)(shape.X + shape.BoundingRect.Width),
            (float)(shape.Y + shape.BoundingRect.Height));

        if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Rectangle) ||
            shape.ShapeType.HasFlag(Core.Enums.ShapeTools.RoundedRectangle))
        {
            canvas.DrawRoundRect(rect, 4f, 4f, paint);

            if (!string.IsNullOrEmpty(shape.FillColor) && SKColor.TryParse(shape.FillColor, out var fill))
            {
                using var fillPaint = new SKPaint { Style = SKPaintStyle.Fill, Color = fill };
                canvas.DrawRoundRect(rect, 4f, 4f, fillPaint);
            }
        }
        else if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Circle) ||
                 shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Ellipse))
        {
            canvas.DrawOval(rect, paint);

            if (!string.IsNullOrEmpty(shape.FillColor) && SKColor.TryParse(shape.FillColor, out var fill))
            {
                using var fillPaint = new SKPaint { Style = SKPaintStyle.Fill, Color = fill };
                canvas.DrawOval(rect, fillPaint);
            }
        }
        else if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Triangle) && shape.Points.Count >= 3)
        {
            using var path = new SKPath();
            path.MoveTo((float)shape.Points[0].X, (float)shape.Points[0].Y);
            path.LineTo((float)shape.Points[1].X, (float)shape.Points[1].Y);
            path.LineTo((float)shape.Points[2].X, (float)shape.Points[2].Y);
            path.Close();
            canvas.DrawPath(path, paint);

            if (!string.IsNullOrEmpty(shape.FillColor) && SKColor.TryParse(shape.FillColor, out var fill))
            {
                using var fillPaint = new SKPaint { Style = SKPaintStyle.Fill, Color = fill };
                canvas.DrawPath(path, fillPaint);
            }
        }
        else
        {
            canvas.DrawRect(rect, paint);
        }
    }

    private void RenderTextBlock(SKCanvas canvas, Core.Models.TextBlock text)
    {
        using var paint = new SKPaint
        {
            IsAntialias = true
        };

        if (SKColor.TryParse(text.Color, out var color))
            paint.Color = color;
        else
            paint.Color = SKColors.White;

        var fontStyle = new SKFontStyle(SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
        if (text.IsBold && text.IsItalic)
            fontStyle = new SKFontStyle(SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Italic);
        else if (text.IsBold)
            fontStyle = new SKFontStyle(SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
        else if (text.IsItalic)
            fontStyle = new SKFontStyle(SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Italic);

        using var typeface = SKTypeface.FromFamilyName(text.FontFamily, fontStyle);
        using var font = new SKFont(typeface, (float)text.FontSize);

        canvas.DrawText(text.Text, (float)text.X, (float)(text.Y + text.FontSize), SKTextAlign.Left, font, paint);
    }

    private byte[] EncodeImage(SKImage image)
    {
        return Format switch
        {
            ImageExportFormat.Png => image.Encode(SKEncodedImageFormat.Png, 100).ToArray(),
            ImageExportFormat.Jpeg => image.Encode(SKEncodedImageFormat.Jpeg, 90).ToArray(),
            ImageExportFormat.Webp => image.Encode(SKEncodedImageFormat.Webp, 90).ToArray(),
            _ => image.Encode(SKEncodedImageFormat.Png, 100).ToArray()
        };
    }
}

public enum ImageExportFormat
{
    Png,
    Jpeg,
    Webp
}
