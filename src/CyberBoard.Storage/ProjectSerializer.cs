using System.Text.Json;
using System.Text.Json.Serialization;

namespace CyberBoard.Storage;

public static class ProjectSerializer
{
    private static readonly Lazy<JsonSerializerOptions> _defaultOptions = new(CreateOptions);

    public static JsonSerializerOptions DefaultOptions => _defaultOptions.Value;

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        options.Converters.Add(new StylusPointConverter());
        options.Converters.Add(new CanvasObjectConverter());
        options.Converters.Add(new ValueTupleConverter());
        return options;
    }

    public static string Serialize(Core.Models.Project project)
    {
        return JsonSerializer.Serialize(project, DefaultOptions);
    }

    public static Core.Models.Project? Deserialize(string json)
    {
        return JsonSerializer.Deserialize<Core.Models.Project>(json, DefaultOptions);
    }

    public static async Task SerializeToFileAsync(Core.Models.Project project, string filePath, CancellationToken ct = default)
    {
        using var fileStream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(fileStream, project, DefaultOptions, ct);
    }

    public static async Task<Core.Models.Project?> DeserializeFromFileAsync(string filePath, CancellationToken ct = default)
    {
        using var fileStream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<Core.Models.Project>(fileStream, DefaultOptions, ct);
    }
}

internal class StylusPointConverter : JsonConverter<Core.Models.StylusPoint>
{
    public override Core.Models.StylusPoint Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject for StylusPoint");

        double x = 0, y = 0, pressure = 1.0, tiltX = 0, tiltY = 0;
        long timestamp = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return new Core.Models.StylusPoint(x, y, pressure, tiltX, tiltY, timestamp);

            var propName = reader.GetString();
            reader.Read();

            switch (propName)
            {
                case "x": x = reader.GetDouble(); break;
                case "y": y = reader.GetDouble(); break;
                case "pressure": pressure = reader.GetDouble(); break;
                case "tiltX": tiltX = reader.GetDouble(); break;
                case "tiltY": tiltY = reader.GetDouble(); break;
                case "timestamp": timestamp = reader.GetInt64(); break;
            }
        }

        throw new JsonException("Unexpected end of StylusPoint");
    }

    public override void Write(Utf8JsonWriter writer, Core.Models.StylusPoint value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("x", value.X);
        writer.WriteNumber("y", value.Y);
        writer.WriteNumber("pressure", value.Pressure);
        writer.WriteNumber("tiltX", value.TiltX);
        writer.WriteNumber("tiltY", value.TiltY);
        writer.WriteNumber("timestamp", value.Timestamp);
        writer.WriteEndObject();
    }
}

internal class CanvasObjectConverter : JsonConverter<Core.Models.CanvasObject>
{
    private static readonly Dictionary<string, Type> TypeMap = new()
    {
        ["stroke"] = typeof(Core.Models.Stroke),
        ["shape"] = typeof(Core.Models.Shape),
        ["textBlock"] = typeof(Core.Models.TextBlock),
        ["insertableObject"] = typeof(Core.Models.InsertableObject)
    };

    public override Core.Models.CanvasObject? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject for CanvasObject");

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("type", out var typeProp))
            throw new JsonException("CanvasObject missing 'type' discriminator");

        var typeName = typeProp.GetString();
        if (typeName is null || !TypeMap.TryGetValue(typeName, out var concreteType))
            throw new JsonException($"Unknown CanvasObject type: {typeName}");

        var rawText = root.GetRawText();
        return (Core.Models.CanvasObject?)JsonSerializer.Deserialize(rawText, concreteType, options);
    }

    public override void Write(Utf8JsonWriter writer, Core.Models.CanvasObject value, JsonSerializerOptions options)
    {
        var typeName = value switch
        {
            Core.Models.Shape => "shape",
            Core.Models.TextBlock => "textBlock",
            Core.Models.InsertableObject => "insertableObject",
            _ => throw new JsonException($"Unknown CanvasObject type: {value.GetType().Name}")
        };

        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(value, value.GetType(), options));
        writer.WriteStartObject();
        writer.WriteString("type", typeName);

        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            prop.WriteTo(writer);
        }

        writer.WriteEndObject();
    }
}

internal class ValueTupleConverter : JsonConverter<(double X, double Y, double Width, double Height)>
{
    public override (double X, double Y, double Width, double Height) Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject for BoundingRect");

        double x = 0, y = 0, width = 0, height = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return (x, y, width, height);

            var propName = reader.GetString();
            reader.Read();

            switch (propName)
            {
                case "x": x = reader.GetDouble(); break;
                case "y": y = reader.GetDouble(); break;
                case "width": width = reader.GetDouble(); break;
                case "height": height = reader.GetDouble(); break;
            }
        }

        throw new JsonException("Unexpected end of BoundingRect");
    }

    public override void Write(Utf8JsonWriter writer, (double X, double Y, double Width, double Height) value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("x", value.X);
        writer.WriteNumber("y", value.Y);
        writer.WriteNumber("width", value.Width);
        writer.WriteNumber("height", value.Height);
        writer.WriteEndObject();
    }
}
