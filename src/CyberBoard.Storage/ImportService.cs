using CyberBoard.Core.Models;
using SkiaSharp;

namespace CyberBoard.Storage;

public class ImportService
{
    public async Task<InsertableObject> ImportImageAsync(string filePath, CancellationToken ct = default)
    {
        return await Task.Run(() =>
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Image file not found: {filePath}");

            using var bitmap = SKBitmap.Decode(filePath);
            if (bitmap is null)
                throw new InvalidOperationException($"Failed to decode image: {filePath}");

            return new InsertableObject
            {
                FilePath = filePath,
                ObjectType = InsertableObjectType.Image,
                Width = bitmap.Width,
                Height = bitmap.Height,
                BoundingRect = (0, 0, bitmap.Width, bitmap.Height)
            };
        }, ct);
    }

    public async Task<List<Page>> ImportPdfAsync(string filePath, CancellationToken ct = default)
    {
        return await Task.Run(() =>
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"PDF file not found: {filePath}");

            var pages = new List<Page>();

            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                using var codec = SKCodec.Create(stream);
                if (codec is not null)
                {
                    var info = codec.Info;
                    pages.Add(new Page
                    {
                        Name = "PDF Page 1",
                        Width = info.Width,
                        Height = info.Height,
                        OrderIndex = 0,
                        Layers =
                        [
                            new Layer
                            {
                                Name = "Content",
                                Objects =
                                [
                                    new InsertableObject
                                    {
                                        FilePath = filePath,
                                        ObjectType = InsertableObjectType.Pdf,
                                        Width = info.Width,
                                        Height = info.Height,
                                        BoundingRect = (0, 0, info.Width, info.Height)
                                    }
                                ]
                            }
                        ]
                    });
                    return pages;
                }
            }
            catch
            {
            }

            var fallbackBitmap = SKBitmap.Decode(filePath);
            var width = fallbackBitmap?.Width ?? 800;
            var height = fallbackBitmap?.Height ?? 600;
            fallbackBitmap?.Dispose();

            pages.Add(new Page
            {
                Name = "PDF Page 1",
                Width = width,
                Height = height,
                OrderIndex = 0,
                Layers =
                [
                    new Layer
                    {
                        Name = "Content",
                        Objects =
                        [
                            new InsertableObject
                            {
                                FilePath = filePath,
                                ObjectType = InsertableObjectType.Pdf,
                                Width = width,
                                Height = height,
                                BoundingRect = (0, 0, width, height)
                            }
                        ]
                    }
                ]
            });

            return pages;
        }, ct);
    }

    public async Task<List<CanvasObject>> ImportSvgAsync(string filePath, CancellationToken ct = default)
    {
        return await Task.Run(() =>
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"SVG file not found: {filePath}");

            var objects = new List<CanvasObject>();

            var svgContent = File.ReadAllBytes(filePath);
            using var stream = new MemoryStream(svgContent);
            using var codec = SKCodec.Create(stream);

            double width = 800;
            double height = 600;

            if (codec is not null)
            {
                width = codec.Info.Width;
                height = codec.Info.Height;
            }
            else
            {
                TryParseSvgDimensions(svgContent, ref width, ref height);
            }

            objects.Add(new InsertableObject
            {
                FilePath = filePath,
                ObjectType = InsertableObjectType.Image,
                Width = width,
                Height = height,
                BoundingRect = (0, 0, width, height)
            });

            return objects;
        }, ct);
    }

    public async Task<List<InsertableObject>> ImportMultipleImagesAsync(
        IEnumerable<string> filePaths,
        CancellationToken ct = default)
    {
        var results = new List<InsertableObject>();
        foreach (var filePath in filePaths)
        {
            ct.ThrowIfCancellationRequested();
            var obj = await ImportImageAsync(filePath, ct);
            results.Add(obj);
        }
        return results;
    }

    private static void TryParseSvgDimensions(byte[] svgContent, ref double width, ref double height)
    {
        try
        {
            var text = System.Text.Encoding.UTF8.GetString(svgContent);
            var widthMatch = System.Text.RegularExpressions.Regex.Match(
                text, @"viewBox\s*=\s""[\d.,\s-]+""");
            if (widthMatch.Success)
            {
                var values = widthMatch.Value
                    .Replace("viewBox", "")
                    .Replace("=", "")
                    .Replace("\"", "")
                    .Trim()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (values.Length == 4 &&
                    double.TryParse(values[2], out var vbWidth) &&
                    double.TryParse(values[3], out var vbHeight))
                {
                    width = vbWidth;
                    height = vbHeight;
                }
            }
        }
        catch
        {
        }
    }
}
