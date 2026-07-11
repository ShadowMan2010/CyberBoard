using System.Globalization;
using System.Text;

namespace CyberBoard.Storage;

public class SvgExporter
{
    public double Scale { get; set; } = 1.0;
    public bool IncludeMetadata { get; set; } = true;

    public async Task ExportPageAsync(Core.Models.Page page, string outputPath, CancellationToken ct = default)
    {
        var svg = GeneratePageSvg(page);
        await File.WriteAllTextAsync(outputPath, svg, Encoding.UTF8, ct);
    }

    public async Task ExportPagesAsync(IEnumerable<Core.Models.Page> pages, string outputDirectory, CancellationToken ct = default)
    {
        Directory.CreateDirectory(outputDirectory);

        foreach (var page in pages)
        {
            ct.ThrowIfCancellationRequested();
            var outputPath = Path.Combine(outputDirectory, $"{page.Id}.svg");
            await ExportPageAsync(page, outputPath, ct);
        }
    }

    public string GeneratePageSvg(Core.Models.Page page)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" version=\"1.1\"");
        sb.AppendFormat(CultureInfo.InvariantCulture, "  width=\"{0}\" height=\"{1}\"", page.Width * Scale, page.Height * Scale);
        sb.AppendLine(">");
        sb.AppendFormat(CultureInfo.InvariantCulture, "  <svg width=\"{0}\" height=\"{1}\">", page.Width, page.Height);
        sb.AppendLine();

        if (IncludeMetadata)
        {
            sb.AppendLine("  <metadata>");
            sb.AppendFormat(CultureInfo.InvariantCulture, "    <title>{0}</title>", EscapeXml(page.Name));
            sb.AppendLine();
            sb.AppendFormat(CultureInfo.InvariantCulture, "    <desc>CyberBoard SVG export</desc>");
            sb.AppendLine();
            sb.AppendLine("  </metadata>");
        }

        if (!string.IsNullOrEmpty(page.BackgroundColor) && !page.BackgroundColor.Equals("#1A1A2E", StringComparison.OrdinalIgnoreCase))
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, "  <rect width=\"{0}\" height=\"{1}\" fill=\"{2}\" />",
                page.Width, page.Height, page.BackgroundColor);
            sb.AppendLine();
        }

        foreach (var layer in page.Layers.Where(l => l.IsVisible))
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, "  <g opacity=\"{0}\">", layer.Opacity.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine();

            foreach (var obj in layer.Objects.Where(o => o.IsVisible))
            {
                switch (obj)
                {
                    case Core.Models.Shape shape:
                        AppendShape(sb, shape);
                        break;
                    case Core.Models.TextBlock text:
                        AppendTextBlock(sb, text);
                        break;
                }
            }

            sb.AppendLine("  </g>");
        }

        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    private static void AppendStroke(StringBuilder sb, Core.Models.Stroke stroke)
    {
        if (stroke.Points.Count < 2) return;

        sb.Append("    <path d=\"");
        sb.AppendFormat(CultureInfo.InvariantCulture, "M{0},{1}", stroke.Points[0].X, stroke.Points[0].Y);

        for (int i = 1; i < stroke.Points.Count; i++)
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, " L{0},{1}", stroke.Points[i].X, stroke.Points[i].Y);
        }

        sb.Append("\"");

        sb.AppendFormat(CultureInfo.InvariantCulture, " stroke=\"{0}\"", stroke.Color);
        sb.AppendFormat(CultureInfo.InvariantCulture, " stroke-width=\"{0}\"", stroke.Thickness);
        sb.AppendFormat(CultureInfo.InvariantCulture, " stroke-opacity=\"{0}\"", stroke.Opacity);
        sb.Append(" stroke-linecap=\"round\" stroke-linejoin=\"round\"");
        sb.Append(" fill=\"none\" />");
        sb.AppendLine();
    }

    private static void AppendShape(StringBuilder sb, Core.Models.Shape shape)
    {
        var x = shape.X;
        var y = shape.Y;
        var w = shape.BoundingRect.Width;
        var h = shape.BoundingRect.Height;

        var strokeAttr = "";
        var fillAttr = "none";

        if (shape.Stroke is not null)
        {
            strokeAttr = string.Format(CultureInfo.InvariantCulture,
                " stroke=\"{0}\" stroke-width=\"{1}\" stroke-opacity=\"{2}\"",
                shape.Stroke.Color, shape.Stroke.Thickness, shape.Stroke.Opacity);
        }

        if (!string.IsNullOrEmpty(shape.FillColor))
            fillAttr = shape.FillColor;

        if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Rectangle) ||
            shape.ShapeType.HasFlag(Core.Enums.ShapeTools.RoundedRectangle))
        {
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "    <rect x=\"{0}\" y=\"{1}\" width=\"{2}\" height=\"{3}\" fill=\"{4}\"{5} />",
                x, y, w, h, fillAttr, strokeAttr);
        }
        else if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Circle))
        {
            var r = Math.Min(w, h) / 2;
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "    <circle cx=\"{0}\" cy=\"{1}\" r=\"{2}\" fill=\"{3}\"{4} />",
                x + w / 2, y + h / 2, r, fillAttr, strokeAttr);
        }
        else if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Ellipse))
        {
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "    <ellipse cx=\"{0}\" cy=\"{1}\" rx=\"{2}\" ry=\"{3}\" fill=\"{4}\"{5} />",
                x + w / 2, y + h / 2, w / 2, h / 2, fillAttr, strokeAttr);
        }
        else if (shape.ShapeType.HasFlag(Core.Enums.ShapeTools.Triangle) && shape.Points.Count >= 3)
        {
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "    <polygon points=\"{0},{1} {2},{3} {4},{5}\" fill=\"{6}\"{7} />",
                shape.Points[0].X, shape.Points[0].Y,
                shape.Points[1].X, shape.Points[1].Y,
                shape.Points[2].X, shape.Points[2].Y,
                fillAttr, strokeAttr);
        }
        else
        {
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "    <rect x=\"{0}\" y=\"{1}\" width=\"{2}\" height=\"{3}\" fill=\"{4}\"{5} />",
                x, y, w, h, fillAttr, strokeAttr);
        }

        sb.AppendLine();
    }

    private static void AppendTextBlock(StringBuilder sb, Core.Models.TextBlock text)
    {
        var fontWeight = text.IsBold ? " font-weight=\"bold\"" : "";
        var fontStyle = text.IsItalic ? " font-style=\"italic\"" : "";
        var textDecoration = text.IsUnderline ? " text-decoration=\"underline\"" : "";

        sb.AppendFormat(CultureInfo.InvariantCulture,
            "    <text x=\"{0}\" y=\"{1}\" font-family=\"{2}\" font-size=\"{3}\"{4}{5}{6} fill=\"{7}\">",
            text.X, text.Y + text.FontSize,
            EscapeXml(text.FontFamily), text.FontSize,
            fontWeight, fontStyle, textDecoration,
            text.Color);
        sb.Append(EscapeXml(text.Text));
        sb.AppendLine("</text>");
    }

    private static string EscapeXml(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}
