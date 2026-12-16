using GuildTools.Core.Models;
using SkiaSharp;

namespace GuildTools.Rendering;

public sealed class MapRenderer
{
    private readonly GridRenderer _gridRenderer = new();

    public void Render(SKCanvas canvas, Map map, Viewport viewport)
    {
        canvas.Clear(new SKColor(24, 27, 31));

        _gridRenderer.Render(canvas, viewport, map.Grid);

        var roomLayer = map.Layers.FirstOrDefault(layer => layer.Type == LayerType.Rooms);
        if (roomLayer?.IsVisible != false)
        {
            foreach (var room in map.Rooms)
            {
                RenderRoom(canvas, room, viewport);
            }
        }
    }

    private static void RenderRoom(SKCanvas canvas, Room room, Viewport viewport)
    {
        if (room.Boundary.Nodes.Count < 3)
            return;

        using var path = new SKPath();
        var firstNode = room.Boundary.Nodes[0];
        var firstScreen = viewport.WorldToScreen(firstNode.Position);
        path.MoveTo((float)firstScreen.X, (float)firstScreen.Y);

        foreach (var node in room.Boundary.Nodes.Skip(1))
        {
            var screen = viewport.WorldToScreen(node.Position);
            path.LineTo((float)screen.X, (float)screen.Y);
        }

        path.Close();

        using var fill = new SKPaint
        {
            Color = new SKColor(room.FillColor.R, room.FillColor.G, room.FillColor.B, room.FillColor.A),
            Style = SKPaintStyle.Fill
        };
        canvas.DrawPath(path, fill);

        using var wall = new SKPaint
        {
            Color = new SKColor(room.WallColor.R, room.WallColor.G, room.WallColor.B, room.WallColor.A),
            StrokeWidth = (float)(room.WallThickness * viewport.Camera.Zoom),
            Style = SKPaintStyle.Stroke,
            IsAntialias = true
        };
        canvas.DrawPath(path, wall);
    }
}
