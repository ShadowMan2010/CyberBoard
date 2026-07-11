using System.IO.Compression;
using System.Text.Json;
using CyberBoard.Core.Models;

namespace CyberBoard.Storage;

public static class CboardFileFormat
{
    private const string ProjectJsonEntry = "project.json";
    private const string PagesDirectory = "pages/";
    private const string StrokesFile = "strokes.json";
    private const string ShapesFile = "shapes.json";
    private const string TextFile = "text.json";
    private const string LayersFile = "layers.json";
    private const string ImagesDirectory = "images/";

    public static void SaveToArchive(Project project, string archivePath)
    {
        using var stream = File.Create(archivePath);
        SaveToStream(project, stream);
    }

    public static void SaveToStream(Project project, Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, true);
        SerializeProjectEntry(archive, project);

        foreach (var notebook in project.Notebooks)
        {
            foreach (var page in notebook.Pages)
            {
                var pagePrefix = $"{PagesDirectory}{page.Id}/";
                WritePageData(archive, page, pagePrefix);
            }
        }
    }

    public static Project LoadFromArchive(string archivePath)
    {
        using var stream = File.OpenRead(archivePath);
        return LoadFromStream(stream);
    }

    public static Project LoadFromStream(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var project = DeserializeProjectEntry(archive);

        foreach (var notebook in project.Notebooks)
        {
            foreach (var page in notebook.Pages)
            {
                var pagePrefix = $"{PagesDirectory}{page.Id}/";
                ReadPageData(archive, page, pagePrefix);
            }
        }

        return project;
    }

    public static void ExtractPageImages(string archivePath, Guid pageId, string outputDirectory)
    {
        using var archive = ZipFile.OpenRead(archivePath);
        var imagesPrefix = $"{PagesDirectory}{pageId}/{ImagesDirectory}";

        foreach (var entry in archive.Entries)
        {
            if (!entry.FullName.StartsWith(imagesPrefix, StringComparison.OrdinalIgnoreCase))
                continue;

            var relativePath = entry.FullName[imagesPrefix.Length..];
            if (string.IsNullOrEmpty(relativePath) || relativePath.EndsWith('/'))
                continue;

            var destPath = Path.Combine(outputDirectory, relativePath);
            var destDir = Path.GetDirectoryName(destPath);
            if (destDir is not null)
                Directory.CreateDirectory(destDir);

            entry.ExtractToFile(destPath, overwrite: true);
        }
    }

    public static bool IsCboardFile(string filePath)
    {
        return filePath.EndsWith(".cboard", StringComparison.OrdinalIgnoreCase);
    }

    private static void SerializeProjectEntry(ZipArchive archive, Project project)
    {
        var entry = archive.CreateEntry(ProjectJsonEntry);
        using var stream = entry.Open();
        JsonSerializer.Serialize(stream, project, ProjectSerializer.DefaultOptions);
    }

    private static Project DeserializeProjectEntry(ZipArchive archive)
    {
        var entry = archive.GetEntry(ProjectJsonEntry);
        if (entry is null)
            throw new InvalidDataException("Archive missing project.json");

        using var stream = entry.Open();
        return JsonSerializer.Deserialize<Project>(stream, ProjectSerializer.DefaultOptions)
            ?? throw new InvalidDataException("Failed to deserialize project.json");
    }

    private static void WritePageData(ZipArchive archive, Page page, string pagePrefix)
    {
        WriteJsonCollection(archive, $"{pagePrefix}{LayersFile}", page.Layers);

        var strokes = page.Layers
            .SelectMany(l => l.Objects)
            .OfType<Stroke>()
            .ToList();
        WriteJsonCollection(archive, $"{pagePrefix}{StrokesFile}", strokes);

        var shapes = page.Layers
            .SelectMany(l => l.Objects)
            .OfType<Shape>()
            .ToList();
        WriteJsonCollection(archive, $"{pagePrefix}{ShapesFile}", shapes);

        var texts = page.Layers
            .SelectMany(l => l.Objects)
            .OfType<TextBlock>()
            .ToList();
        WriteJsonCollection(archive, $"{pagePrefix}{TextFile}", texts);
    }

    private static void ReadPageData(ZipArchive archive, Page page, string pagePrefix)
    {
        var layers = ReadJsonCollection<List<Layer>>(archive, $"{pagePrefix}{LayersFile}");
        if (layers is not null)
            page.Layers = layers;

        var strokes = ReadJsonCollection<List<Stroke>>(archive, $"{pagePrefix}{StrokesFile}");
        var shapes = ReadJsonCollection<List<Shape>>(archive, $"{pagePrefix}{ShapesFile}");
        var texts = ReadJsonCollection<List<TextBlock>>(archive, $"{pagePrefix}{TextFile}");

        if (strokes is not null || shapes is not null || texts is not null)
        {
            var objects = new List<CanvasObject>();
            if (shapes is not null) objects.AddRange(shapes);
            if (texts is not null) objects.AddRange(texts);

            if (page.Layers.Count == 0)
            {
                page.Layers.Add(new Layer
                {
                    Name = "Default",
                    Objects = objects
                });
            }
            else
            {
                foreach (var layer in page.Layers)
                {
                    layer.Objects = objects.Where(o => o.LayerId == layer.Id).ToList();
                }
            }
        }
    }

    private static void WriteJsonCollection<T>(ZipArchive archive, string entryName, T collection)
    {
        var entry = archive.CreateEntry(entryName);
        using var stream = entry.Open();
        JsonSerializer.Serialize(stream, collection, ProjectSerializer.DefaultOptions);
    }

    private static T? ReadJsonCollection<T>(ZipArchive archive, string entryName)
    {
        var entry = archive.GetEntry(entryName);
        if (entry is null) return default;

        using var stream = entry.Open();
        return JsonSerializer.Deserialize<T>(stream, ProjectSerializer.DefaultOptions);
    }
}
