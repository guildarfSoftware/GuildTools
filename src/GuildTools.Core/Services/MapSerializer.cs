using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Serializes and deserializes maps to/from JSON format with versioning support.
/// </summary>
public sealed class MapSerializer : IMapSerializer
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters =
        {
            new PointJsonConverter(),
            new RectJsonConverter(),
            new ColorJsonConverter()
        }
    };

    public string FormatIdentifier { get; } = "guild-tools-map";
    public int CurrentVersion { get; } = 1;

    public string Serialize(Map map)
    {
        if (map == null)
            throw new ArgumentNullException(nameof(map));

        var wrapper = new MapFileWrapper
        {
            Format = FormatIdentifier,
            Version = CurrentVersion,
            Map = map
        };

        return JsonSerializer.Serialize(wrapper, SerializerOptions);
    }

    public Map Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException("JSON string is empty", nameof(json));

        var wrapper = JsonSerializer.Deserialize<MapFileWrapper>(json, SerializerOptions);

        if (wrapper == null)
            throw new InvalidDataException("Failed to deserialize map file");

        if (wrapper.Format != FormatIdentifier)
            throw new InvalidDataException($"Invalid format identifier: {wrapper.Format}");

        if (wrapper.Version != CurrentVersion)
            throw new InvalidDataException($"Unsupported version: {wrapper.Version}");

        return wrapper.Map!;
    }

    private sealed class MapFileWrapper
    {
        [JsonPropertyName("format")]
        public string Format { get; set; } = string.Empty;

        [JsonPropertyName("version")]
        public int Version { get; set; }

        [JsonPropertyName("map")]
        public Map? Map { get; set; }
    }

    private sealed class PointJsonConverter : JsonConverter<Point>
    {
        public override Point Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;

            return new Point(
                root.GetProperty("x").GetDouble(),
                root.GetProperty("y").GetDouble()
            );
        }

        public override void Write(Utf8JsonWriter writer, Point value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("x", value.X);
            writer.WriteNumber("y", value.Y);
            writer.WriteEndObject();
        }
    }

    private sealed class RectJsonConverter : JsonConverter<Rect>
    {
        public override Rect Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;

            return new Rect(
                root.GetProperty("x").GetDouble(),
                root.GetProperty("y").GetDouble(),
                root.GetProperty("width").GetDouble(),
                root.GetProperty("height").GetDouble()
            );
        }

        public override void Write(Utf8JsonWriter writer, Rect value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("x", value.X);
            writer.WriteNumber("y", value.Y);
            writer.WriteNumber("width", value.Width);
            writer.WriteNumber("height", value.Height);
            writer.WriteEndObject();
        }
    }

    private sealed class ColorJsonConverter : JsonConverter<Color>
    {
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;

            return new Color(
                (byte)root.GetProperty("r").GetInt32(),
                (byte)root.GetProperty("g").GetInt32(),
                (byte)root.GetProperty("b").GetInt32(),
                root.TryGetProperty("a", out var a) ? (byte)a.GetInt32() : (byte)255
            );
        }

        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("r", value.R);
            writer.WriteNumber("g", value.G);
            writer.WriteNumber("b", value.B);
            writer.WriteNumber("a", value.A);
            writer.WriteEndObject();
        }
    }
}