using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides file operations for maps: save, load, export, and create new maps.
/// </summary>
public interface IMapFileService
{
    /// <summary>
    /// Loads a map from a file.
    /// </summary>
    Task<Map> LoadAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a map to a file.
    /// </summary>
    Task SaveAsync(Map map, string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports a map as a PNG image.
    /// </summary>
    Task<string> ExportPngAsync(Map map, MapExportOptions options, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new map with default settings.
    /// </summary>
    Map NewMap(MapCreateOptions options);
}

/// <summary>
/// Options for creating a new map.
/// </summary>
public sealed class MapCreateOptions
{
    public string? Name { get; init; }
    public GridSettings? Grid { get; init; }
    public CameraState? Camera { get; init; }
}

/// <summary>
/// Options for exporting a map as PNG.
/// </summary>
public sealed class MapExportOptions
{
    /// <summary>
    /// Output resolution in pixels per foot. If null, uses the map's current grid setting.
    /// </summary>
    public double? PixelsPerFoot { get; init; }

    /// <summary>
    /// If true, exports the entire map bounds. If false, exports only the current viewport.
    /// </summary>
    public bool ExportFullMap { get; init; } = true;

    /// <summary>
    /// Background color for the exported image.
    /// </summary>
    public Color? BackgroundColor { get; init; }
}