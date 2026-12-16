using GuildTools.Core.Models;
using GuildTools.Core.Services;
using SkiaSharp;

namespace GuildTools.Rendering;

public sealed class PngExporter
{
    private readonly MapRenderer _renderer = new();

    public void Export(Map map, MapExportOptions options, string path)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Output path is required.", nameof(path));

        var bounds = GetMapBounds(map);
        if (bounds.IsEmpty)
            bounds = new Rect(0, 0, 100, 100);

        var pixelsPerFoot = options.PixelsPerFoot ?? map.Grid.PixelsPerFoot;
        if (!double.IsFinite(pixelsPerFoot) || pixelsPerFoot <= 0)
            throw new ArgumentOutOfRangeException(nameof(options), "PixelsPerFoot must be positive.");

        var width = Math.Max(1, (int)Math.Ceiling(bounds.Width * pixelsPerFoot / 20));
        var height = Math.Max(1, (int)Math.Ceiling(bounds.Height * pixelsPerFoot / 20));

        using var bitmap = new SKBitmap(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);

        var background = options.BackgroundColor;
        var backgroundColor = background == null
            ? new SKColor(24, 27, 31)
            : new SKColor(background.R, background.G, background.B, background.A);
        canvas.Clear(backgroundColor);

        var camera = new Camera(
            new Point(bounds.Left + bounds.Width * 0.5, bounds.Top + bounds.Height * 0.5),
            1.0);
        var viewport = new Viewport(width, height, camera);

        var exportMap = map;
        _renderer.Render(canvas, exportMap, viewport);

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.Create(path);
        data.SaveTo(stream);
    }

    private static Rect GetMapBounds(Map map)
    {
        var points = new List<Point>();

        foreach (var room in map.Rooms)
        {
            points.AddRange(room.Boundary.Nodes.Select(node => node.Position));
        }

        foreach (var freeWall in map.FreeWalls)
        {
            points.AddRange(freeWall.Graph.Nodes.Select(node => node.Position));
        }

        foreach (var entity in map.Entities)
        {
            points.Add(new Point(entity.Position.X - entity.Radius, entity.Position.Y - entity.Radius));
            points.Add(new Point(entity.Position.X + entity.Radius, entity.Position.Y + entity.Radius));
        }

        if (points.Count == 0)
            return Rect.Empty;

        var xs = points.Select(point => point.X).ToArray();
        var ys = points.Select(point => point.Y).ToArray();
        return Rect.FromPoints(
            new Point(xs.Min(), ys.Min()),
            new Point(xs.Max(), ys.Max()));
    }
}
