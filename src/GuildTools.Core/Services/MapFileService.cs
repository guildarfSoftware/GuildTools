using System.IO;
using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides file operations for maps: save, load, export, and create new maps.
/// </summary>
public sealed class MapFileService : IMapFileService
{
    private readonly IMapSerializer _serializer;
    private readonly IMapValidationService _validationService;

    public MapFileService() : this(new MapSerializer(), new MapValidationService())
    {
    }

    public MapFileService(IMapSerializer serializer, IMapValidationService validationService)
    {
        _serializer = serializer;
        _validationService = validationService;
    }

    public async Task<Map> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path is empty", nameof(path));

        if (!File.Exists(path))
            throw new FileNotFoundException("Map file not found", path);

        var json = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);

        var map = _serializer.Deserialize(json);

        // Validate the loaded map
        var validationResults = _validationService.Validate(map);
        var errors = validationResults.Where(r => r.IsError).ToList();
        if (errors.Any())
        {
            var errorMessages = string.Join(Environment.NewLine, errors.Select(e => e.Message));
            throw new InvalidDataException($"Map file contains validation errors:{Environment.NewLine}{errorMessages}");
        }

        return map;
    }

    public async Task SaveAsync(Map map, string path, CancellationToken cancellationToken = default)
    {
        if (map == null)
            throw new ArgumentNullException(nameof(map));

        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path is empty", nameof(path));

        // Validate before saving
        var validationResults = _validationService.Validate(map);
        var errors = validationResults.Where(r => r.IsError).ToList();
        if (errors.Any())
        {
            var errorMessages = string.Join(Environment.NewLine, errors.Select(e => e.Message));
            throw new InvalidDataException($"Cannot save map with validation errors:{Environment.NewLine}{errorMessages}");
        }

        // Ensure directory exists
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = _serializer.Serialize(map);
        await File.WriteAllTextAsync(path, json, cancellationToken).ConfigureAwait(false);
    }

    public async Task<string> ExportPngAsync(Map map, MapExportOptions options, CancellationToken cancellationToken = default)
    {
        if (map == null)
            throw new ArgumentNullException(nameof(map));

        if (options == null)
            throw new ArgumentNullException(nameof(options));

        // PNG export is handled by the Rendering layer
        // This is a placeholder that will be implemented when Rendering is integrated
        throw new NotImplementedException(
            "PNG export requires the Rendering layer (GuildTools.Rendering). " +
            "This will be implemented in Phase 2."
        );
    }

    public Map NewMap(MapCreateOptions options)
    {
        var name = options?.Name ?? "Untitled Map";
        var grid = options?.Grid ?? new GridSettings();
        var camera = options?.Camera ?? new CameraState();

        var map = new Map
        {
            Name = name,
            Grid = grid,
            Camera = camera,
            Layers =
            {
                new Layer { Type = LayerType.Background, IsVisible = true, IsLocked = false },
                new Layer { Type = LayerType.Rooms, IsVisible = true, IsLocked = false },
                new Layer { Type = LayerType.FreeWalls, IsVisible = true, IsLocked = false },
                new Layer { Type = LayerType.Entities, IsVisible = true, IsLocked = false },
                new Layer { Type = LayerType.Overlays, IsVisible = true, IsLocked = true }
            }
        };

        return map;
    }
}