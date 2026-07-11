using SkiaSharp;

namespace CyberBoard.Storage;

public class PdfExporter
{
    public PageSizing PageSizing { get; set; } = PageSizing.MatchCanvas;
    public PdfPageSize CustomPageSize { get; set; } = new(210, 297);
    public int Dpi { get; set; } = 300;

    public async Task ExportProjectAsync(Core.Models.Project project, string outputPath, CancellationToken ct = default)
    {
        var pages = project.Notebooks.SelectMany(n => n.Pages).ToList();
        await ExportPagesAsync(pages, outputPath, ct);
    }

    public async Task ExportNotebookAsync(Core.Models.Notebook notebook, string outputPath, CancellationToken ct = default)
    {
        await ExportPagesAsync(notebook.Pages, outputPath, ct);
    }

    public async Task ExportPagesAsync(IEnumerable<Core.Models.Page> pages, string outputPath, CancellationToken ct = default)
    {
        var pageList = pages.ToList();
        if (pageList.Count == 0) return;

        var doc = SKDocument.CreatePdf(outputPath, (float)Dpi);

        using (doc)
        {
            foreach (var page in pageList)
            {
                ct.ThrowIfCancellationRequested();

                var (pageWidth, pageHeight) = GetPageDimensions(page);
                var canvas = doc.BeginPage((float)pageWidth, (float)pageHeight);

                var scaleX = (float)(pageWidth / page.Width);
                var scaleY = (float)(pageHeight / page.Height);
                var scale = Math.Min(scaleX, scaleY);

                canvas.Scale(scale);

                var renderer = new ImageExporter { Dpi = Dpi };
                RenderBackground(canvas, page);
                RenderContent(canvas, page);

                doc.EndPage();
            }
        }

        await Task.CompletedTask;
    }

    public async Task ExportPageAsync(Core.Models.Page page, string outputPath, CancellationToken ct = default)
    {
        await ExportPagesAsync(new[] { page }, outputPath, ct);
    }

    private (double Width, double Height) GetPageDimensions(Core.Models.Page page)
    {
        return PageSizing switch
        {
            PageSizing.MatchCanvas => (page.Width, page.Height),
            PageSizing.A4 => (595.0, 842.0),
            PageSizing.A3 => (842.0, 1191.0),
            PageSizing.Letter => (612.0, 792.0),
            PageSizing.Custom => (CustomPageSize.WidthMm * 72.0 / 25.4, CustomPageSize.HeightMm * 72.0 / 25.4),
            _ => (page.Width, page.Height)
        };
    }

    private void RenderBackground(SKCanvas canvas, Core.Models.Page page)
    {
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

    private void RenderContent(SKCanvas canvas, Core.Models.Page page)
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
            path.LineTo((float)stroke.Points[i].X, (float)stroke.Points[i].Y);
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

        canvas.DrawRect(rect, paint);

        if (!string.IsNullOrEmpty(shape.FillColor) && SKColor.TryParse(shape.FillColor, out var fill))
        {
            using var fillPaint = new SKPaint { Style = SKPaintStyle.Fill, Color = fill };
            canvas.DrawRect(rect, fillPaint);
        }
    }

    private void RenderTextBlock(SKCanvas canvas, Core.Models.TextBlock text)
    {
        using var paint = new SKPaint { IsAntialias = true };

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
}

public enum PageSizing
{
    MatchCanvas,
    A4,
    A3,
    Letter,
    Custom
}

public class PdfPageSize
{
    public double WidthMm { get; set; }
    public double HeightMm { get; set; }

    public PdfPageSize(double widthMm, double heightMm)
    {
        WidthMm = widthMm;
        HeightMm = heightMm;
    }
}
